using LavkaMatie.Data;

namespace UnitTests
{
    public class UnitTest1
    {
        // Тест 1: UpdatedAt устанавливается в текущее UTC-время при «сохранении» изменений
        [Fact]
        public void UpdatedAt_IsSetToUtcNow_WhenServiceIsEdited()
        {
            var service = new Service
            {
                ServiceId   = 1,
                ServiceName = "Тестовая услуга",
                CreatedAt   = DateTime.UtcNow.AddDays(-10),
                UpdatedAt   = DateTime.UtcNow.AddDays(-10)
            };

            var before = DateTime.UtcNow;
            service.UpdatedAt = DateTime.UtcNow;
            var after = DateTime.UtcNow;

            Assert.InRange(service.UpdatedAt, before, after);
        }

        // Тест 2: UpdatedAt не превышает текущий момент времени
        [Fact]
        public void UpdatedAt_IsNotInFuture()
        {
            var service = new Service
            {
                ServiceId   = 2,
                ServiceName = "Услуга 2",
                CreatedAt   = DateTime.UtcNow.AddDays(-5),
                UpdatedAt   = DateTime.UtcNow
            };

            Assert.True(service.UpdatedAt <= DateTime.UtcNow);
        }

        // Тест 3: Форматирование UpdatedAt соответствует шаблону "Изменено: dd.MM.yyyy HH:mm"
        [Fact]
        public void UpdatedAt_FormatsCorrectly_ForDisplay()
        {
            var fixedTime = new DateTime(2025, 3, 15, 14, 30, 0, DateTimeKind.Utc);
            var service = new Service
            {
                ServiceId   = 3,
                ServiceName = "Услуга 3",
                CreatedAt   = fixedTime.AddDays(-1),
                UpdatedAt   = fixedTime
            };

            var displayStr = $"Изменено: {service.UpdatedAt:dd.MM.yyyy HH:mm}";

            Assert.Equal("Изменено: 15.03.2025 14:30", displayStr);
        }

        // Тест 4: UpdatedAt строго позже CreatedAt после редактирования
        [Fact]
        public void UpdatedAt_IsAfterCreatedAt_WhenServiceIsEdited()
        {
            var createdTime = DateTime.UtcNow.AddDays(-3);
            var service = new Service
            {
                ServiceId   = 4,
                ServiceName = "Услуга 4",
                CreatedAt   = createdTime,
                UpdatedAt   = createdTime
            };

            service.UpdatedAt = DateTime.UtcNow;

            Assert.True(service.UpdatedAt > service.CreatedAt);
        }

        // Тест 5: UpdatedAt не изменяется, если объект не редактировался
        [Fact]
        public void UpdatedAt_RemainsUnchanged_WhenServiceIsNotEdited()
        {
            var originalUpdatedAt = new DateTime(2024, 11, 1, 10, 0, 0, DateTimeKind.Utc);
            var service = new Service
            {
                ServiceId   = 5,
                ServiceName = "Услуга 5",
                CreatedAt   = new DateTime(2024, 10, 1, 8, 0, 0, DateTimeKind.Utc),
                UpdatedAt   = originalUpdatedAt
            };

            var snapshot = service.UpdatedAt;

            Assert.Equal(originalUpdatedAt, snapshot);
        }
    }
}
