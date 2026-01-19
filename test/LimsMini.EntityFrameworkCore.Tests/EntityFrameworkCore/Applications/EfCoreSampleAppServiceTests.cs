using LimsMini.Samples;
using Xunit;

namespace LimsMini.EntityFrameworkCore.Applications;

[Collection(LimsMiniTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<LimsMiniEntityFrameworkCoreTestModule>
{

}
