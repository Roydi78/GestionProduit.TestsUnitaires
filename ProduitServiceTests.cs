using API.Data;
using API.Data.Service.Produit;
using API.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GestionProduit.Tests
{
    public class ProduitServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Unique DB par test
                .Options;

            return new AppDbContext(options);
        }

        private Produit CreateProduit(string name = "Test", string description = "Produit de test", decimal price = 10.0m)
        {
            return new Produit
            {
                Name = name,
                Description = description,
                Price = price
            };
        }

        [Fact]
        public async Task _AjouteUnProduitCorrectement()
        {
            using var context = CreateContext();
            var service = new ProduitService(context);
            var produit = CreateProduit();

            await service.Add(produit);
            var produits = context.Produits.ToList();

            Assert.Single(produits);
            Assert.Equal("Test", produits[0].Name);
        }

        [Fact]
        public async Task _RetourneLeProduitCorrectement()
        {
            using var context = CreateContext();
            var service = new ProduitService(context);
            var produit = CreateProduit();
            await service.Add(produit);

            var result = await service.GetProductId(produit.Id);

            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);
        }

        [Fact]
        public async Task _RetourneTousLesProduits()
        {
            using var context = CreateContext();
            var service = new ProduitService(context);
            await service.Add(CreateProduit("Produit 1", "Description 1", 10.0m));
            await service.Add(CreateProduit("Produit 2", "Description 2", 20.0m));

            var produits = await service.GetAll();

            Assert.Equal(2, produits.Count());
            Assert.Contains(produits, p => p.Name == "Produit 1");
            Assert.Contains(produits, p => p.Name == "Produit 2");
        }

        [Fact]
        public async Task _ModifieUnProduitCorrectement()
        {
            using var context = CreateContext();
            var service = new ProduitService(context);
            var produit = CreateProduit("Produit 1");
            await service.Add(produit);

            produit.Name = "Produit Modifié";
            await service.Update(produit);

            var updatedProduit = await service.GetProductId(produit.Id);

            Assert.NotNull(updatedProduit);
            Assert.Equal("Produit Modifié", updatedProduit.Name);
        }

        [Fact]
        public async Task _SupprimeUnProduitCorrectement()
        {
            using var context = CreateContext();
            var service = new ProduitService(context);
            var produit = CreateProduit("Produit à supprimer");
            await service.Add(produit);

            await service.Delete(produit.Id);
            var deletedProduit = await service.GetProductId(produit.Id);

            Assert.Null(deletedProduit);
        }
    }
}
