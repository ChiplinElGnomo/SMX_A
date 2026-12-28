namespace SMX_A
{
    // Lo que devuelven los métodos de Firebasethings en lugar de un simple true/false.
    // Dice si fue bien y, si no, POR QUÉ falló (un CodigoEstado).
    public class Resultado
    {
        public bool Ok { get; }
        public CodigoEstado? Error { get; }

        protected Resultado(bool ok, CodigoEstado? error)
        {
            Ok = ok;
            Error = error;
        }

        public static Resultado Exito() => new Resultado(true, null);
        public static Resultado Fallo(CodigoEstado error) => new Resultado(false, error);
    }

    // Igual que Resultado, pero además lleva un valor cuando todo va bien (por ejemplo la lista de actividades descargada)
    public class Resultado<T> : Resultado
    {
        public T? Valor { get; }

        private Resultado(bool ok, T? valor, CodigoEstado? error) : base(ok, error)
        {
            Valor = valor;
        }

        public static Resultado<T> ConValor(T valor) => new Resultado<T>(true, valor, null);
        public static Resultado<T> ConError(CodigoEstado error) => new Resultado<T>(false, default, error);
    }
}
