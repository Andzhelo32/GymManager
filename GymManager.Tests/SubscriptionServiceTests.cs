using GymManager.Data.Models;
using GymManager.Data.Repositories;
using GymManager.Services.Implementations;
using Moq; 
using Xunit; 

namespace GymManager.Tests
{
    public class SubscriptionServiceTests
    {
        private readonly Mock<IMemberRepository> _mockMemberRepo;
        private readonly Mock<ISubscriptionRepository> _mockSubRepo;
        private readonly SubscriptionService _service;

        public SubscriptionServiceTests()
        {
            _mockMemberRepo = new Mock<IMemberRepository>();
            _mockSubRepo = new Mock<ISubscriptionRepository>();

            _service = new SubscriptionService(_mockMemberRepo.Object, _mockSubRepo.Object);
        }

        [Fact]
        public async Task ActivateSubscription_ShouldThrowException_WhenMemberDoesNotExist()
        {
            var memberId = Guid.NewGuid();

            _mockMemberRepo
                .Setup(repo => repo.GetByIdAsync(memberId))
                .ReturnsAsync((Member)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.ActivateSubscriptionAsync(memberId, "Premium"));
        }
        [Fact]
        public async Task ActivateSubscription_ShouldCreateSubscription_WhenMemberExists()
        {
            var memberId = Guid.NewGuid();
            var existingMember = new Member { Id = memberId, FirstName = "Test", LastName = "User" };

            _mockMemberRepo
                .Setup(repo => repo.GetByIdAsync(memberId))
                .ReturnsAsync(existingMember);

            await _service.ActivateSubscriptionAsync(memberId, "Monthly");

            _mockSubRepo.Verify(repo => repo.CreateAsync(It.IsAny<Subscription>()), Times.Once);
        }
    }
}