using LimsMini.Tasks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace LimsMini.EntityFrameworkCore;

public static class TaskModelBuilderExtensions
{
    public static void ConfigureTasks(this ModelBuilder builder)
    {
        builder.Entity<AppTask>(b =>
        {
            b.ToTable("AppTasks");
            b.ConfigureByConvention();

            b.Property(x => x.Title).IsRequired().HasMaxLength(128);
            b.Property(x => x.Description).HasMaxLength(2048);

            b.Property(x => x.Priority).IsRequired();
            b.Property(x => x.Status).IsRequired();

            b.HasIndex(x => x.Title);
            b.HasIndex(x => x.Status);
        });
    }
}