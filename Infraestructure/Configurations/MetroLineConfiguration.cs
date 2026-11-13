using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Entities;

namespace Infraestructure.Configurations
{
    public class MetroLineConfiguration : IEntityTypeConfiguration<MetroLine>
    {

        public void Configure(EntityTypeBuilder<MetroLine> builder)
        {
            builder.ToTable("MetroLine");
            //builder.Property(p => p.);
        }
    }
}

