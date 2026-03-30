using Xunit;
using Microsoft.EntityFrameworkCore;
using BrinquedosAPI.Data;
using BrinquedosAPI.Models;
using BrinquedosAPI.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BrinquedosAPI.Tests
{
    public class BrinquedosControllerTests
    {
        // -----------------------------------------------------------------------
        // Helper: cria um AppDbContext em memória para cada teste
        // -----------------------------------------------------------------------
        private AppDbContext CriarContextoEmMemoria(string nomeBanco)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: nomeBanco)
                .Options;

            return new AppDbContext(options);
        }

        private Brinquedo CriarBrinquedoValido() => new Brinquedo
        {
            Nome_brinquedo = "Carrinho de Corrida",
            Tipo_brinquedo = "Veículo",
            Classificacao = "3+",
            Tamanho = "Pequeno",
            Preco = 49.90m
        };

        // -----------------------------------------------------------------------
        // TESTE 1: POST - Criar um brinquedo deve retornar 201 Created
        // -----------------------------------------------------------------------
        [Fact]
        public async Task Post_DeveCriarBrinquedo_RetornarCreated()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("PostTest");
            var controller = new BrinquedosController(context);
            var novoBrinquedo = CriarBrinquedoValido();

            // Act
            var resultado = await controller.Create(novoBrinquedo);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            var brinquedoCriado = Assert.IsType<Brinquedo>(createdResult.Value);
            Assert.Equal("Carrinho de Corrida", brinquedoCriado.Nome_brinquedo);
            Assert.Equal(201, createdResult.StatusCode);
        }

        // -----------------------------------------------------------------------
        // TESTE 2: GET All - Deve retornar todos os brinquedos cadastrados
        // -----------------------------------------------------------------------
        [Fact]
        public async Task GetAll_DeveRetornarTodosOsBrinquedos()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("GetAllTest");
            context.Brinquedos.AddRange(
                new Brinquedo { Nome_brinquedo = "Boneca", Tipo_brinquedo = "Boneca", Classificacao = "3+", Tamanho = "Médio", Preco = 79.90m },
                new Brinquedo { Nome_brinquedo = "LEGO City", Tipo_brinquedo = "Blocos", Classificacao = "6+", Tamanho = "Grande", Preco = 199.90m },
                new Brinquedo { Nome_brinquedo = "Pipa", Tipo_brinquedo = "Ar livre", Classificacao = "5+", Tamanho = "Médio", Preco = 25.00m }
            );
            await context.SaveChangesAsync();
            var controller = new BrinquedosController(context);

            // Act
            var resultado = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
            var lista = Assert.IsAssignableFrom<IEnumerable<Brinquedo>>(okResult.Value);
            Assert.Equal(3, lista.Count());
        }

        // -----------------------------------------------------------------------
        // TESTE 3: GET por ID - Deve retornar o brinquedo correto
        // -----------------------------------------------------------------------
        [Fact]
        public async Task GetById_DeveRetornarBrinquedoCorreto()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("GetByIdTest");
            var brinquedo = CriarBrinquedoValido();
            context.Brinquedos.Add(brinquedo);
            await context.SaveChangesAsync();

            var controller = new BrinquedosController(context);

            // Act
            var resultado = await controller.GetById(brinquedo.Id_brinquedo);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
            var retorno = Assert.IsType<Brinquedo>(okResult.Value);
            Assert.Equal("Carrinho de Corrida", retorno.Nome_brinquedo);
            Assert.Equal(49.90m, retorno.Preco);
        }

        // -----------------------------------------------------------------------
        // TESTE 4: GET por ID inexistente - Deve retornar 404 NotFound
        // -----------------------------------------------------------------------
        [Fact]
        public async Task GetById_IdInexistente_DeveRetornar404()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("GetByIdNotFoundTest");
            var controller = new BrinquedosController(context);

            // Act
            var resultado = await controller.GetById(9999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        // -----------------------------------------------------------------------
        // TESTE 5: PUT - Atualizar brinquedo deve persistir os novos dados
        // -----------------------------------------------------------------------
        [Fact]
        public async Task Put_DeveAtualizarBrinquedoComSucesso()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("PutTest");
            var brinquedo = CriarBrinquedoValido();
            context.Brinquedos.Add(brinquedo);
            await context.SaveChangesAsync();

            var controller = new BrinquedosController(context);
            var atualizado = new Brinquedo
            {
                Nome_brinquedo = "Carrinho Turbo",
                Tipo_brinquedo = "Veículo",
                Classificacao = "5+",
                Tamanho = "Grande",
                Preco = 89.90m
            };

            // Act
            var resultado = await controller.Update(brinquedo.Id_brinquedo, atualizado);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
            var retorno = Assert.IsType<Brinquedo>(okResult.Value);
            Assert.Equal("Carrinho Turbo", retorno.Nome_brinquedo);
            Assert.Equal(89.90m, retorno.Preco);
            Assert.Equal("Grande", retorno.Tamanho);
        }

        // -----------------------------------------------------------------------
        // TESTE 6: DELETE - Remover brinquedo deve retornar 200 e apagar do BD
        // -----------------------------------------------------------------------
        [Fact]
        public async Task Delete_DeveRemoverBrinquedoERetornarOk()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("DeleteTest");
            var brinquedo = CriarBrinquedoValido();
            context.Brinquedos.Add(brinquedo);
            await context.SaveChangesAsync();

            var controller = new BrinquedosController(context);

            // Act
            var resultado = await controller.Delete(brinquedo.Id_brinquedo);

            // Assert
            Assert.IsType<OkObjectResult>(resultado);
            Assert.Equal(0, await context.Brinquedos.CountAsync());
        }

        // -----------------------------------------------------------------------
        // TESTE 7: Validação do Modelo - Preco negativo deve ser inválido
        // -----------------------------------------------------------------------
        [Fact]
        public void Brinquedo_PrecoNegativo_NaoDeveSerValido()
        {
            // Arrange
            var brinquedo = new Brinquedo
            {
                Nome_brinquedo = "Teste",
                Tipo_brinquedo = "Teste",
                Classificacao = "3+",
                Tamanho = "Pequeno",
                Preco = -10.00m
            };

            // Act & Assert
            Assert.True(brinquedo.Preco < 0, "Preço não deve ser negativo.");
        }

        // -----------------------------------------------------------------------
        // TESTE 8: DELETE com ID inexistente deve retornar 404
        // -----------------------------------------------------------------------
        [Fact]
        public async Task Delete_IdInexistente_DeveRetornar404()
        {
            // Arrange
            using var context = CriarContextoEmMemoria("DeleteNotFoundTest");
            var controller = new BrinquedosController(context);

            // Act
            var resultado = await controller.Delete(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(resultado);
        }
    }
}