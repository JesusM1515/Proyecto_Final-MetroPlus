namespace Shared.Domain.Entities
{
    /*Cuando una estacion puede pertenecer a varias líneas, por ejemplo, si permite hacer transbordo/transfer.
     IdStation y IdMetroLine son para identificar las fk, su funcion es almacenar e identificar las entidades relacionadas
     Station y MetroLine son propiedades que permiten navegar directamente hacia las entidades relacionadas
     De esta manera se cargan las relaciones de antemano y se evita tener que hacer dos consultas*/
    public sealed class LineStation
    {
        public int IdMetroLine { get; private set; }

        public MetroLine MetroLine { get; private set; } = default!;

        public int IdStation { get; private set; }

        public Stations Station { get; private set; } = default!;

        public int SequenceOrder { get; private set; }

        private LineStation() { }
    }

}
