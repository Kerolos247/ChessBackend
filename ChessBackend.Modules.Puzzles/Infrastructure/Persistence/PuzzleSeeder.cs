using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using ChessBackend.Modules.Puzzles.Domain.Entities;
using ChessBackend.Modules.Puzzles.Domain.Interfaces;

namespace ChessBackend.Modules.Puzzles.Infrastructure.Persistence;

public class LichessPuzzleCsvRow
{
    public string FenBoardState { get; set; } = string.Empty;
    public string SolutionMoves { get; set; } = string.Empty;
}

public sealed class LichessPuzzleCsvMap : ClassMap<LichessPuzzleCsvRow>
{
    public LichessPuzzleCsvMap()
    {
        Map(m => m.FenBoardState).Index(1);
        Map(m => m.SolutionMoves).Index(2);
    }
}

public class PuzzleSeeder
{
    private const string CsvFilePath = @"C:\Users\kero\Downloads\lichess_db_puzzle.csv\lichess_db_puzzle.csv";
    private const int MaxPuzzlesToSeed = 5000;

    private readonly IPuzzleRepository _puzzleRepository;
    private readonly ILogger<PuzzleSeeder> _logger;

    public PuzzleSeeder(IPuzzleRepository puzzleRepository, ILogger<PuzzleSeeder> logger)
    {
        _puzzleRepository = puzzleRepository;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        if (await _puzzleRepository.AnyAsync())
        {
            _logger.LogInformation("Puzzles table already contains data. Skipping seeding.");
            return;
        }

        if (!File.Exists(CsvFilePath))
        {
            _logger.LogWarning("Lichess puzzle CSV file not found at {CsvFilePath}. Skipping seeding.", CsvFilePath);
            return;
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false,
            MissingFieldFound = null,
            BadDataFound = null
        };

        var puzzlesToInsert = new List<Puzzle>(MaxPuzzlesToSeed);

        using var reader = new StreamReader(CsvFilePath);
        using var csv = new CsvReader(reader, config);
        csv.Context.RegisterClassMap<LichessPuzzleCsvMap>();

        while (await csv.ReadAsync() && puzzlesToInsert.Count < MaxPuzzlesToSeed)
        {
            var row = csv.GetRecord<LichessPuzzleCsvRow>();
            if (row == null || string.IsNullOrWhiteSpace(row.FenBoardState) || string.IsNullOrWhiteSpace(row.SolutionMoves))
                continue;

            if (string.Equals(row.FenBoardState.Trim(), "FEN", StringComparison.OrdinalIgnoreCase))
                continue;

            puzzlesToInsert.Add(new Puzzle
            {
                Id = Guid.NewGuid(),
                FenBoardState = row.FenBoardState.Trim(),
                SolutionMoves = row.SolutionMoves.Trim()
            });
        }

        if (puzzlesToInsert.Count > 0)
        {
            await _puzzleRepository.AddRangeAsync(puzzlesToInsert);
            _logger.LogInformation("Successfully seeded {Count} puzzles into the database.", puzzlesToInsert.Count);
        }
    }
}
