namespace Auditorias
{
    class Program
    {
        static void Main(string[] args)
        {
            Usuario usuario = new("Samuel", "198.222.123.169");
            TablaUditoria au1 = new(usuario);
            Auditoria aud = new($"logs/audit-{DateTime.Now.ToString("yyyy-MM-dd")}.log");
            aud.Log(au1.ToString());
        }
    }
}