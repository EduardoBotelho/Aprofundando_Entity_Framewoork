namespace Entity_Framework.Context
{
    public class Agenda : DBContext
    {
        public AgendaContext(DBContextOptions<AgendaContext> options) : base(options)
        {
        }

        public DBSet<Contato> Contatos { get; set; }
    }
}