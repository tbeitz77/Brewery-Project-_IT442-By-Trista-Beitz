using System;
using System.Linq;
using bitsEFClasses;
using bitsEFClasses.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
namespace bitsTest
{
    public class RecieveIngredientsDeliveryTests
    {
        private bitsContext _context = null!;

        [SetUp]
        public void Setup()
        {
            var connectionString = ConfigureDB.GetMySqlConnectionString();

            var options = new DbContextOptionsBuilder<bitsContext>()
                .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
                .Options;

            _context = new bitsContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void GetIngredients_ReturnsRecords()
        {
            var ingredients = _context.Ingredients
                .Include(i => i.IngredientType)
                .Include(i => i.UnitType)
                .OrderBy(i => i.Name)
                .ToList();

            Assert.That(ingredients, Is.Not.Empty);
        }

        [Test]
        public void GetIngredientById_ReturnsMatchingRecord()
        {
            var expected = _context.Ingredients.First();
            var actual = _context.Ingredients.Find(expected.IngredientId);

            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.Name, Is.EqualTo(expected.Name));
        }

        [Test]
        public void GetIngredientsAboveReorderPoint_FiltersRecords()
        {
            var filtered = _context.Ingredients
                .Where(i => i.OnHandQuantity >= i.ReorderPoint)
                .ToList();

            Assert.That(filtered, Is.All.Matches<Ingredient>(i => i.OnHandQuantity >= i.ReorderPoint));
        }

        [Test]
        public void GetIngredientValues_CalculatesInventoryValue()
        {
            var items = _context.Ingredients
                .Select(i => new
                {
                    i.Name,
                    Value = (decimal)i.OnHandQuantity * i.UnitCost
                })
                .ToList();

            Assert.That(items, Is.Not.Empty);
            Assert.That(items.All(x => x.Value >= 0m), Is.True);
        }

        [Test]
        public void ReceiveDelivery_AddsAdditionAndUpdatesOnHand()
        {
            using var tx = _context.Database.BeginTransaction();

            var ingredient = _context.Ingredients.First();
            var supplier = _context.Suppliers.First();
            var addedQty = 10.0;
            var startingQty = ingredient.OnHandQuantity;

            _context.IngredientInventoryAdditions.Add(new IngredientInventoryAddition
            {
                IngredientId = ingredient.IngredientId,
                SupplierId = supplier.SupplierId,
                TransactionDate = DateTime.UtcNow,
                Quantity = addedQty,
                QuantityRemaining = addedQty,
                UnitCost = ingredient.UnitCost
            });

            ingredient.OnHandQuantity = startingQty + addedQty;
            _context.SaveChanges();

            var updated = _context.Ingredients.Find(ingredient.IngredientId)!;
            Assert.That(updated.OnHandQuantity, Is.EqualTo(startingQty + addedQty));
            Assert.That(_context.IngredientInventoryAdditions.Any(a => a.IngredientId == ingredient.IngredientId && a.Quantity == addedQty), Is.True);

            tx.Rollback();
        }
    }
}