namespace Clase1.Logica
{
    public class AdivinarNumero
    {

        private int numeroRandom;
        private int numeroElegido;

        public void ElegirNumero()
        {
            Random random = new Random();
            numeroRandom = random.Next(1, 100);
        }

        public int ObtenerNumero()
        {
            return numeroRandom;
        }

        public int ObtenerDiferencia(int numeroUno, int numeroDos)
        {
            return Math.Abs(numeroUno - numeroDos);
        }

        // falte test de juego terminado 

        public bool esNumeroNoValido(int numeroElegido)
        {
            if (numeroElegido < 1 || numeroElegido > 100)
            {
                return true;
            }
            return false;
        }

        public bool esCaracterValido(string p, out int numeroElegido)
        {
            return int.TryParse(p, out numeroElegido);

        }


    }
}
