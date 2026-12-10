using DotFixAPI.DTOs;

namespace DotFixAPI.Interfaces
{
	public interface IFormExtractionService
	{
		Task<AutofillResponseDto> ExtrairAsync(AutofillRequestDto request, CancellationToken cancellationToken = default);
	}
}
