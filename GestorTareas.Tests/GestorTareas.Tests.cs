using Xunit;

namespace GestorTareas.Tests
{
    public class TareaTests
    {
        [Fact]
        public void NuevaTarea_NoCompletada()
        {
            var t = new Tarea { Descripcion = "Probar" };
            Assert.False(t.Completada);
        }

        [Fact]
        public void MarcarCompletada_CambiaEstado()
        {
            var t = new Tarea();
            t.Completada = true;
            Assert.True(t.Completada);
        }
    }
}