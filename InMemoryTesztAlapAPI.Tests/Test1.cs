using InMemoryTesztAlapAPI.Controllers;
using InMemoryTesztAlapAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InMemoryTesztAlapAPI.Tests
{
    [TestClass]
    public sealed class Test1
    {
        FogadooraContext _context;
        TalakozoController _controller;

        [TestInitialize]
        public void Init()
        {
            var options = new DbContextOptionsBuilder<FogadooraContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            _context = new FogadooraContext(options);

            Talalkozo talalkozo = new()
            {
                Id = 1,
                Megnevezes = "Találkozó 1",
                Kezdes = DateTime.Now,
                Hossz = 60,
                Helyszin = "Iroda"
            };

            Talalkozo talalkozo2 = new()
            {
                Id = 2,
                Megnevezes = "Találkozó 2",
                Kezdes = DateTime.Now.AddHours(1),
                Hossz = 30,
                Helyszin = "Kávézó"
            };

            _context.Talalkozos.AddRange(talalkozo, talalkozo2);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();
            _controller = new TalakozoController(_context);
        }

        [TestMethod]
        public void GetAllTest_Valid()
        {
            var keres = _controller.GetAll();
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(OkObjectResult));
            var eredmeny = keres as OkObjectResult;
            Assert.IsNotNull(eredmeny);
            Assert.IsInstanceOfType(eredmeny.Value, typeof(List<Talalkozo>));
            List<Talalkozo> talalkozok = eredmeny.Value as List<Talalkozo>;

            Assert.IsNotNull(talalkozok);
            Assert.AreEqual(2, talalkozok.Count);
        }

        [TestMethod]
        public void GetByIdTest_Valid()
        {
            var keres = _controller.GetById(1);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(OkObjectResult));

            var eredmeny = keres as OkObjectResult;
            Assert.IsNotNull(eredmeny);

            Assert.IsInstanceOfType(eredmeny.Value, typeof(Talalkozo));
            Talalkozo talakozo = eredmeny.Value as Talalkozo;

            Assert.IsNotNull(talakozo);
            Assert.AreEqual(1, talakozo.Id);
        }

        [TestMethod]
        public void GetByIdTest_NotFound()
        {
            var keres = _controller.GetById(999);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(NotFoundObjectResult));
            Assert.AreEqual("Nincs találkozó ezzel az ID-val.", (keres as NotFoundObjectResult).Value);
        }

        [TestMethod]
        public void CreateTest_Valid()
        {
            Talalkozo ujTalakozo = new()
            {
                Id = 3,
                Megnevezes = "Találkozó 3",
                Kezdes = DateTime.Now.AddHours(2),
                Hossz = 45,
                Helyszin = "Park"
            };

            var keres = _controller.Create(ujTalakozo);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(ObjectResult));

            var eredmeny = keres as ObjectResult;
            Assert.IsNotNull(eredmeny);
            Assert.AreEqual(201, eredmeny.StatusCode);
            Assert.AreEqual("Sikeres rögzítés", eredmeny.Value);

            var talakozoInDb = _context.Talalkozos.Find(3);
            Assert.IsNotNull(talakozoInDb);
            Assert.AreEqual("Találkozó 3", talakozoInDb.Megnevezes);
        }

        [TestMethod]
        public void UpdateTest_Valid()
        {
            Talalkozo modositottTalakozo = new()
            {
                Id = 1,
                Megnevezes = "Frissített Találkozó 1",
                Kezdes = DateTime.Now,
                Hossz = 90,
                Helyszin = "Iroda"
            };

            var keres = _controller.Update(modositottTalakozo);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(ObjectResult));

            var eredmeny = keres as ObjectResult;
            Assert.IsNotNull(eredmeny);
            Assert.AreEqual(200, eredmeny.StatusCode);
            Assert.AreEqual("Sikeres módosítás", eredmeny.Value);

            var talakozoInDb = _context.Talalkozos.Find(1);
            Assert.IsNotNull(talakozoInDb);
            Assert.AreEqual("Frissített Találkozó 1", talakozoInDb.Megnevezes);
        }

        [TestMethod]
        public void UpdateTest_NotFound()
        {
            Talalkozo modositottTalakozo = new()
            {
                Id = 999,
                Megnevezes = "Nem létező Találkozó",
                Kezdes = DateTime.Now,
                Hossz = 30,
                Helyszin = "Iroda"
            };
            var keres = _controller.Update(modositottTalakozo);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(NotFoundObjectResult));

            var eredmeny = keres as NotFoundObjectResult;
            Assert.IsNotNull(eredmeny);
            Assert.AreEqual("Nincs találkozó ezzel az ID-val.", eredmeny.Value);
        }

        [TestMethod]
        public void DeleteTest_Valid()
        {
            var keres = _controller.Delete(1);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(ObjectResult));

            var eredmeny = keres as ObjectResult;
            Assert.IsNotNull(eredmeny);
            Assert.AreEqual(200, eredmeny.StatusCode);
            Assert.AreEqual("Sikeres törlés", eredmeny.Value);

            var talakozoInDb = _context.Talalkozos.Find(1);
            Assert.IsNull(talakozoInDb);
        }

        [TestMethod]
        public void DeleteTest_NotFound()
        {
            var keres = _controller.Delete(999);
            Assert.IsNotNull(keres);
            Assert.IsInstanceOfType(keres, typeof(NotFoundObjectResult));

            var eredmeny = keres as NotFoundObjectResult;
            Assert.IsNotNull(eredmeny);
            Assert.AreEqual("Nincs találkozó ezzel az ID-val.", eredmeny.Value);
        }
    }
}
