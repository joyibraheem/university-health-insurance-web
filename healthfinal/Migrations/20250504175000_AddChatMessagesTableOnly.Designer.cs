using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using UniversityHealthInsurance.Data;

namespace UniversityHealthInsurance.Data.Migrations
{
    [DbContext(typeof(HealthDbContext))]
    [Migration("20250504175000_AddChatMessagesTableOnly")]
    partial class AddChatMessagesTableOnly
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.4")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("UniversityHealthInsurance.Models.ChatMessageModel", b =>
            {
                b.Property<int>("MessageID")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("MessageID"));

                b.Property<int>("ConsultationID")
                    .HasColumnType("int");

                b.Property<string>("MessageText")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<int>("SenderID")
                    .HasColumnType("int");

                b.Property<DateTime>("SentAt")
                    .HasColumnType("datetime2");

                b.HasKey("MessageID");

                b.HasIndex("ConsultationID");

                b.ToTable("ChatMessages");
            });

            modelBuilder.Entity("UniversityHealthInsurance.Models.ChatMessageModel", b =>
            {
                b.HasOne("UniversityHealthInsurance.Models.VirtualConsultationModel", "Consultation")
                    .WithMany()
                    .HasForeignKey("ConsultationID")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Consultation");
            });
        }
    }
} 