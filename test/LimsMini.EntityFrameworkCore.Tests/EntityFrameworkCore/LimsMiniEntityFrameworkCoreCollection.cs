using Xunit;

namespace LimsMini.EntityFrameworkCore;

[CollectionDefinition(LimsMiniTestConsts.CollectionDefinitionName)]
public class LimsMiniEntityFrameworkCoreCollection : ICollectionFixture<LimsMiniEntityFrameworkCoreFixture>
{

}
