using LimsMini.Samples;
using Xunit;

namespace LimsMini.EntityFrameworkCore.Domains;

[Collection(LimsMiniTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<LimsMiniEntityFrameworkCoreTestModule>
{

}
