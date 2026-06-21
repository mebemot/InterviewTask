using Fines.Api;
using Fines.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Fines.Tests
{
    public class ValidationExceptionHandlerTests
    {
        private readonly Mock<IProblemDetailsService> _mockProblemDetailsService;
        private readonly ValidationExceptionHandler _handler;

        public ValidationExceptionHandlerTests()
        {
            _mockProblemDetailsService = new Mock<IProblemDetailsService>();
            _handler = new ValidationExceptionHandler(_mockProblemDetailsService.Object);
        }

        [Fact]
        public async Task TryHandleAsync_WhenValidationException_WritesProblemDetailsAndReturnsTrue()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();
            _mockProblemDetailsService
                .Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
                .ReturnsAsync(true);

            // Act
            var handled = await _handler.TryHandleAsync(
                httpContext, new ValidationException("bad input"), CancellationToken.None);

            // Assert
            Assert.True(handled);
            Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);
            _mockProblemDetailsService.Verify(
                s => s.TryWriteAsync(It.Is<ProblemDetailsContext>(c =>
                    c.HttpContext == httpContext &&
                    c.ProblemDetails.Status == StatusCodes.Status400BadRequest &&
                    c.ProblemDetails.Detail == "bad input")),
                Times.Once);
        }

        [Fact]
        public async Task TryHandleAsync_WhenOtherException_ReturnsFalseAndDoesNotWrite()
        {
            // Arrange
            var httpContext = new DefaultHttpContext();

            // Act
            var handled = await _handler.TryHandleAsync(
                httpContext, new InvalidOperationException("boom"), CancellationToken.None);

            // Assert (other exceptions are passed on to the default handler)
            Assert.False(handled);
            _mockProblemDetailsService.Verify(
                s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()),
                Times.Never);
        }
    }
}
