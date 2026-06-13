using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Achievements;

public interface ICertificateRuleAppService : IApplicationService
{
    Task<List<CertificateRuleDto>> GetListAsync();

    Task<CertificateRuleDto> GetAsync(Guid id);

    Task<CertificateRuleDto> CreateAsync(CreateUpdateCertificateRuleDto input);

    Task<CertificateRuleDto> UpdateAsync(Guid id, CreateUpdateCertificateRuleDto input);

    Task SetActiveAsync(Guid id, bool isActive);

    Task DeleteAsync(Guid id);
}
