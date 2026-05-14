using ArchiveIterator.Collections;
using ArchiveIterator.Models;

namespace ArchiveIterator.Data;

public static class ArchiveSeeder
{
    public static DocumentArchive CreateDemoArchive()
    {
        var archive = new DocumentArchive();

        archive.Add(new Document
        {
            Id = 1,
            Title = "AnnualReport.pdf",
            Author = "Elena Petrova",
            Category = "Finance",
            CreatedAt = new DateTime(2026, 3, 20),
            Priority = DocumentPriority.Critical,
            Tags = ["annual", "audit", "finance"],
            Size = 1_340_000
        });

        archive.Add(new Document
        {
            Id = 2,
            Title = "Contract-Delta.docx",
            Author = "Ivan Smirnov",
            Category = "Legal",
            CreatedAt = new DateTime(2025, 11, 12),
            Priority = DocumentPriority.High,
            Tags = ["contract", "client"],
            Size = 420_000
        });

        archive.Add(new Document
        {
            Id = 3,
            Title = "Payroll-April.xlsx",
            Author = "Elena Petrova",
            Category = "Finance",
            CreatedAt = new DateTime(2026, 4, 8),
            Priority = DocumentPriority.High,
            Tags = ["payroll", "finance"],
            Size = 860_000
        });

        archive.Add(new Document
        {
            Id = 4,
            Title = "ArchitectureMap.vsdx",
            Author = "Max Orlov",
            Category = "Engineering",
            CreatedAt = new DateTime(2024, 8, 15),
            Priority = DocumentPriority.Medium,
            Tags = ["architecture", "system"],
            Size = 2_500_000
        });

        archive.Add(new Document
        {
            Id = 5,
            Title = "HiringPlan.md",
            Author = "Anna Volkova",
            Category = "HR",
            CreatedAt = new DateTime(2026, 1, 10),
            Priority = DocumentPriority.Low,
            Tags = ["hiring", "people"],
            Size = 120_000
        });

        archive.Add(new Document
        {
            Id = 6,
            Title = "IncidentReview.pdf",
            Author = "Max Orlov",
            Category = "Engineering",
            CreatedAt = new DateTime(2026, 5, 1),
            Priority = DocumentPriority.Critical,
            Tags = ["incident", "security"],
            Size = 780_000
        });

        return archive;
    }
}
