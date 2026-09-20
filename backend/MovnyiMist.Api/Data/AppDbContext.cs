using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovnyiMist.Api.Models;

namespace MovnyiMist.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Level> Levels => Set<Level>();
    public DbSet<Situation> Situations => Set<Situation>();
    public DbSet<LearningItem> LearningItems => Set<LearningItem>();
    public DbSet<UserDictionaryItem> UserDictionaryItems => Set<UserDictionaryItem>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<TestAttempt> TestAttempts => Set<TestAttempt>();
    public DbSet<TestAnswer> TestAnswers => Set<TestAnswer>();
    public DbSet<Progress> Progress => Set<Progress>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Level>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<Situation>().HasIndex(x => x.Slug).IsUnique();

        builder.Entity<UserDictionaryItem>()
            .HasKey(x => new { x.UserId, x.LearningItemId });

        builder.Entity<Progress>()
            .HasKey(x => new { x.UserId, x.SituationId });

        builder.Entity<Progress>()
            .Property(x => x.BestScorePercent)
            .HasPrecision(5, 2);

        builder.Entity<TestAttempt>()
            .Property(x => x.ScorePercent)
            .HasPrecision(5, 2);

        builder.Entity<ApplicationUser>()
            .HasOne(x => x.Level)
            .WithMany()
            .HasForeignKey(x => x.LevelId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Level>().HasData(
            new Level { Id = 1, Code = "A1", Name = "Початковий рівень A1" },
            new Level { Id = 2, Code = "A2", Name = "Початковий рівень A2" }
        );

        builder.Entity<Situation>().HasData(
            new Situation { Id = 1, LevelId = 1, Slug = "cafe", Title = "У кав'ярні", Description = "Базові репліки для замовлення та оплати." },
            new Situation { Id = 2, LevelId = 1, Slug = "transport", Title = "У транспорті", Description = "Фрази для маршруту, квитків та зупинок." },
            new Situation { Id = 3, LevelId = 1, Slug = "shop", Title = "У магазині", Description = "Покупки, ціна, кількість і оплата." }
        );

        builder.Entity<LearningItem>().HasData(
            new LearningItem { Id = 1, SituationId = 1, UkrainianText = "Можна меню?", EnglishTranslation = "May I have the menu?", Context = "Звернення до офіціанта після того, як ви сіли за столик.", ExampleResponse = "Так, звичайно. Ось меню." },
            new LearningItem { Id = 2, SituationId = 1, UkrainianText = "Я хотів би замовити каву.", EnglishTranslation = "I would like to order coffee.", Context = "Ввічливе оформлення замовлення.", ExampleResponse = "Яку саме каву ви бажаєте?" },
            new LearningItem { Id = 3, SituationId = 1, UkrainianText = "Рахунок, будь ласка.", EnglishTranslation = "The bill, please.", Context = "Фраза перед оплатою замовлення.", ExampleResponse = "Звичайно, одну хвилину." },
            new LearningItem { Id = 4, SituationId = 2, UkrainianText = "Де найближча зупинка?", EnglishTranslation = "Where is the nearest stop?", Context = "Запит про зупинку громадського транспорту.", ExampleResponse = "За рогом праворуч." },
            new LearningItem { Id = 5, SituationId = 3, UkrainianText = "Скільки це коштує?", EnglishTranslation = "How much does it cost?", Context = "Уточнення ціни товару.", ExampleResponse = "Сто двадцять гривень." },
            new LearningItem { Id = 6, SituationId = 2, UkrainianText = "Мені потрібен квиток до центру.", EnglishTranslation = "I need a ticket to the city centre.", Context = "Купівля квитка на громадський транспорт.", ExampleResponse = "Один квиток?" },
            new LearningItem { Id = 7, SituationId = 2, UkrainianText = "На якій зупинці мені виходити?", EnglishTranslation = "Which stop should I get off at?", Context = "Уточнення потрібної зупинки під час поїздки.", ExampleResponse = "Виходьте на наступній зупинці." },
            new LearningItem { Id = 8, SituationId = 3, UkrainianText = "У вас є це більшого розміру?", EnglishTranslation = "Do you have this in a larger size?", Context = "Запит про інший розмір товару.", ExampleResponse = "Так, зараз подивлюся." },
            new LearningItem { Id = 9, SituationId = 3, UkrainianText = "Можна оплатити карткою?", EnglishTranslation = "Can I pay by card?", Context = "Уточнення способу оплати на касі.", ExampleResponse = "Так, звичайно." }
        );

        builder.Entity<Test>().HasData(
            new Test { Id = 1, SituationId = 1, Title = "Перевірка: У кав'ярні" },
            new Test { Id = 2, SituationId = 2, Title = "Перевірка: У транспорті" },
            new Test { Id = 3, SituationId = 3, Title = "Перевірка: У магазині" }
        );

        builder.Entity<Question>().HasData(
            new Question { Id = 1, TestId = 1, Prompt = "Як ввічливо попросити рахунок?", OptionsJson = "[\"Рахунок, будь ласка.\",\"Де зупинка?\",\"Скільки це коштує?\"]", CorrectAnswer = "Рахунок, будь ласка." },
            new Question { Id = 2, TestId = 1, Prompt = "Яка фраза підходить для замовлення кави?", OptionsJson = "[\"Я хотів би замовити каву.\",\"Можна квиток?\",\"Де лікар?\"]", CorrectAnswer = "Я хотів би замовити каву." },
            new Question { Id = 3, TestId = 2, Prompt = "Як запитати про найближчу зупинку?", OptionsJson = "[\"Де найближча зупинка?\",\"Рахунок, будь ласка.\",\"Скільки це коштує?\"]", CorrectAnswer = "Де найближча зупинка?" },
            new Question { Id = 4, TestId = 2, Prompt = "Що сказати, якщо потрібен квиток до центру?", OptionsJson = "[\"Мені потрібен квиток до центру.\",\"Я хотів би замовити каву.\",\"Можна оплатити карткою?\"]", CorrectAnswer = "Мені потрібен квиток до центру." },
            new Question { Id = 5, TestId = 3, Prompt = "Як запитати ціну товару?", OptionsJson = "[\"Скільки це коштує?\",\"Де найближча зупинка?\",\"Рахунок, будь ласка.\"]", CorrectAnswer = "Скільки це коштує?" },
            new Question { Id = 6, TestId = 3, Prompt = "Як запитати про оплату карткою?", OptionsJson = "[\"Можна оплатити карткою?\",\"На якій зупинці мені виходити?\",\"Можна меню?\"]", CorrectAnswer = "Можна оплатити карткою?" }
        );
    }
}
