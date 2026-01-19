using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using System.Management;
using System.Collections.Generic;
using System.Security.Cryptography;

public class DatabaseInitializer
{
    private readonly string databasePath = @"C:\MyDataApp\Data";
    private readonly string databaseName = "Elnafeza_Data";
    private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True";

    public async Task InitializeDatabaseAsync()
    {
        try
        {
            string databaseFile = Path.Combine(databasePath, $"{databaseName}.mdf");
            string logFile = Path.Combine(databasePath, $"{databaseName}_Log.ldf");

            if (!Directory.Exists(databasePath))
                Directory.CreateDirectory(databasePath);

            if (!File.Exists(databaseFile))
                await CreateDatabaseAsync(databaseFile, logFile);

            await ApplyMigrationsAndSeedDataAsync();
        }
        catch (Exception ex)
        {
            LogError(ex);
            MessageBox.Show($"خطأ أثناء إعداد قاعدة البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
        }
    }
    private async Task CreateDatabaseAsync(string databaseFile, string logFile)
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // Check if the database exists
            string checkDbQuery = $"SELECT database_id FROM sys.databases WHERE name = '{databaseName}'";
            using var checkCommand = new SqlCommand(checkDbQuery, connection);
            var exists = await checkCommand.ExecuteScalarAsync();

            if (exists != null)
            {
                // Drop the database if it already exists
                string dropDbQuery = $@"
                ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{databaseName}];";
                using var dropCommand = new SqlCommand(dropDbQuery, connection);
                await dropCommand.ExecuteNonQueryAsync();
            }

            // Create the new database
            string createDbQuery = $@"
            CREATE DATABASE [{databaseName}]
            ON (NAME = '{databaseName}', FILENAME = '{databaseFile}')
            LOG ON (NAME = '{databaseName}_Log', FILENAME = '{logFile}');";
            using var createCommand = new SqlCommand(createDbQuery, connection);
            await createCommand.ExecuteNonQueryAsync();

            // MessageBox.Show($"Database {databaseName} created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            LogError(ex);
            //MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            // Application.Exit();
        }
    }


    private async Task ApplyMigrationsAndSeedDataAsync()
    {
        try
        {
            using var dbContext = new AppDbContext();
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                await dbContext.Database.MigrateAsync();

            // إضافة بيانات الإعدادات إذا لم تكن موجودة
            if (!await dbContext.Settings.AnyAsync())
            {
                await dbContext.Settings.AddAsync(new Setting
                {
                    EmailMain = "alnafeda.1@gmail.com",
                    PasswordEmail = "zgnr nzyk vtqu fzty",
                    WidthWeb = 200,
                    HeightWeb = 200,
                    WidthWebMain = 1280,
                    HeightWebMain = 621,
                    HeightWebZoom = 690,
                    WidthWebZoom = 1190,
                    AccesseCode = "El542003",
                });
            }

            // إضافة بيانات التنشيط إذا لم تكن موجودة
            if (!await dbContext.Activations.AnyAsync())
            {
                await dbContext.Activations.AddAsync(new Activation
                {
                    ActiveCode = null,
                    SerialNumber = GetSerialNumber(),
                    ActiveSystem = false,
                    TrialStartDate = DateTime.Now,
                    TrialEndDate = DateTime.Now.AddDays(2),
                });
            }

            // إضافة أكواد التفعيل إذا لم تكن موجودة
            if (!await dbContext.ActivationsCode.AnyAsync())
            {
                var activationCodes = new List<ActiveCode>
            {
                new() { Code = "A1B2C3D4E5F6G7H8", SerialNumber = null, IsUsed = false },
                new() { Code = "J9K8L7M6N5O4P3Q2", SerialNumber = null, IsUsed = false },
                new() { Code = "R1S2T3U4V5W6X7Y8", SerialNumber = null, IsUsed = false },
                new() { Code = "Z9A8B7C6D5E4F3G2", SerialNumber = null, IsUsed = false },
                new() { Code = "H1I2J3K4L5M6N7O8", SerialNumber = null, IsUsed = false },
                new() { Code = "P9Q8R7S6T5U4V3W2", SerialNumber = null, IsUsed = false },
                new() { Code = "X1Y2Z3A4B5C6D7E8", SerialNumber = null, IsUsed = false },
                new() { Code = "F9G8H7I6J5K4L3M2", SerialNumber = null, IsUsed = false },
                new() { Code = "N1O2P3Q4R5S6T7U8", SerialNumber = null, IsUsed = false },
                new() { Code = "V9W8X7Y6Z5A4B3C2", SerialNumber = null, IsUsed = false },
                new() { Code = "D1E2F3G4H5I6J7K8", SerialNumber = null, IsUsed = false },
                new() { Code = "L9M8N7O6P5Q4R3S2", SerialNumber = null, IsUsed = false },
                new() { Code = "T1U2V3W4X5Y6Z7A8", SerialNumber = null, IsUsed = false },
                new() { Code = "B9C8D7E6F5G4H3I2", SerialNumber = null, IsUsed = false },
                new() { Code = "J1K2L3M4N5O6P7Q8", SerialNumber = null, IsUsed = false },
                new() { Code = "R9S8T7U6V5W4X3Y2", SerialNumber = null, IsUsed = false },
                new() { Code = "Z1A2B3C4D5E6F7G8", SerialNumber = null, IsUsed = false },
                new() { Code = "H9I8J7K6L5M4N3O2", SerialNumber = null, IsUsed = false },
                new() { Code = "P1Q2R3S4T5U6V7W8", SerialNumber = null, IsUsed = false },
                new() { Code = "X9Y8Z7A6B5C4D3E2", SerialNumber = null, IsUsed = false },
                new() { Code = "F1G2H3I4J5K6L7M8", SerialNumber = null, IsUsed = false },
                new() { Code = "N9O8P7Q6R5S4T3U2", SerialNumber = null, IsUsed = false },
                new() { Code = "V1W2X3Y4Z5A6B7C8", SerialNumber = null, IsUsed = false },
                new() { Code = "D9E8F7G6H5I4J3K2", SerialNumber = null, IsUsed = false },
                new() { Code = "L1M2N3O4P5Q6R7S8", SerialNumber = null, IsUsed = false },
                new() { Code = "T9U8V7W6X5Y4Z3A2", SerialNumber = null, IsUsed = false },
                new() { Code = "B1C2D3E4F5G6H7I8", SerialNumber = null, IsUsed = false },
                new() { Code = "J9K8L7M6N5O4P3Q2", SerialNumber = null, IsUsed = false },
                new() { Code = "R1S2T3U4V5W6X7Y8", SerialNumber = null, IsUsed = false },
                new() { Code = "Z9A8B7C6D5E4F3G2", SerialNumber = null, IsUsed = false }
            };

                await dbContext.ActivationsCode.AddRangeAsync(activationCodes);
            }

            await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            LogError(ex);
            // MessageBox.Show($"خطأ أثناء تطبيق التحديثات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            // Application.Exit();
        }
    }

    private void LogError(Exception ex)
    {
        string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_log.txt");
        File.AppendAllText(logFilePath, $"{DateTime.Now}: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}");
    }

    private string GetSerialNumber()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BIOS");
            foreach (var queryObj in searcher.Get())
            {
                return queryObj["SerialNumber"]?.ToString();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving serial number: {ex.Message}");
        }
        return "Unknown";  // Fallback
    }

}
