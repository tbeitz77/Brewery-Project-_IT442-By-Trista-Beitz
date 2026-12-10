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
            foreach (var i in ingredients)
            {
                TestContext.Out.WriteLine($"{i.IngredientId} | {i.Name} | type: {i.IngredientType.Name} | Unit: {i.UnitType.Name} | OnHand: {i.OnHandQuantity} | UnitCost:{i.UnitCost}");
            }
        }

        [Test]
        public void GetIngredientById_ReturnsMatchingRecord()
        {
            var expected = _context.Ingredients.First();
            var actual = _context.Ingredients.Find(expected.IngredientId);

            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.Name, Is.EqualTo(expected.Name));
            TestContext.Out.WriteLine($"Searched ID: {expected.IngredientId}");
            TestContext.Out.WriteLine($"Expected: {expected.Name} | OnHand: {expected.OnHandQuantity} | Cost: {expected.UnitCost}");
            TestContext.Out.WriteLine($"Actual:   {actual.Name} | OnHand: {actual.OnHandQuantity} | Cost: {actual.UnitCost}");
        }

        [Test]
        public void GetIngredientsAboveReorderPoint_FiltersRecords()
        {
            var filtered = _context.Ingredients
                .Where(i => i.OnHandQuantity >= i.ReorderPoint)
                .ToList();

            Assert.That(filtered, Is.All.Matches<Ingredient>(i => i.OnHandQuantity >= i.ReorderPoint));
            TestContext.Out.WriteLine($"Ingredients at or above reorder point ({filtered.Count}):");
            foreach (var item in filtered)
            {
                TestContext.Out.WriteLine($"ID: {item.IngredientId} | Name: {item.Name} | OnHand: {item.OnHandQuantity} | ReorderPoint: {item.ReorderPoint}");
            }
        }
    }
}