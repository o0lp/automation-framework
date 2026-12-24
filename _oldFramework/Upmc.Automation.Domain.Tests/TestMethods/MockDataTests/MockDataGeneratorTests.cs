using Bogus;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Upmc.Automation.Domain.MockData.Abstractions;
using Upmc.Automation.Domain.MockData.Aliases;
using Upmc.Automation.Domain.MockData.Core;
using Upmc.Automation.Domain.MockData.Extensions;

namespace Upmc.Automation.Domain.Tests.TestMethods.MockDataTests;

[TestClass]
[TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Domain, TestTrait.Mocks)]
public sealed class MockDataGeneratorTests : BaseTest
{
    [TestMethod]
    public void GenerateMock_DefaultConventions_GeneratesExpectedValues()
    {
        var registry = MockDataRegistry.CreateDefault();

        var model = registry.GenerateMock<SimpleModel>(options => options.NullableProbability = 0);

        Verify(model.Id > 0).IsTrue("Verifies generated Id is greater than zero.");
        Verify(model.Name).IsNotNullOrEmpty("Verifies generated Name is not null or empty.");
        Verify(model.CreatedDate != default).IsTrue("Verifies generated CreatedDate is populated.");
    }

    [TestMethod]
    public void GenerateMock_WithAliasAttribute_UsesAliasGenerator()
    {
        var registry = MockDataRegistry.CreateDefault();

        var model = registry.GenerateMock<AliasedModel>(options => options.NullableProbability = 0);

        Verify(model.Email).Contains("@", "Verifies alias-based email generation contains '@'.");
    }

    [TestMethod]
    public void GenerateMock_WithRegisteredOverride_UsesOverride()
    {
        var registry = MockDataRegistry.CreateDefault();
        registry.RegisterOverride(new OverrideModelMockOverride());

        var model = registry.GenerateMock<OverrideModel>();

        Verify(model.Id).Equals(777, "Verifies registered override sets Id to expected value.");
        Verify(model.Name).Equals("override-name", "Verifies registered override sets Name to expected value.");
    }

    [TestMethod]
    public void GenerateMockMany_WithSeed_IsDeterministic()
    {
        var registry = MockDataRegistry.CreateDefault();

        var firstRun = registry.GenerateMockMany<SeededModel>(3, options => options.Seed = 12345);
        var secondRun = registry.GenerateMockMany<SeededModel>(3, options => options.Seed = 12345);

        var firstJson = JsonConvert.SerializeObject(firstRun);
        var secondJson = JsonConvert.SerializeObject(secondRun);

        Verify(firstJson).Equals(secondJson, "Verifies seeded generation returns deterministic serialized output.");
    }

    [TestMethod]
    public void GenerateMock_DefaultRegistryOverload_WithConfiguredRegistry_UsesOverride()
    {
        var model = MockDataExtensions.GenerateMock<OverrideModel>(
            configureRegistry: registry => registry.RegisterOverride(new OverrideModelMockOverride()));

        Verify(model.Id).Equals(777, "Verifies default-registry overload applies configured override for Id.");
        Verify(model.Name).Equals("override-name", "Verifies default-registry overload applies configured override for Name.");
    }

    [TestMethod]
    public void GenerateMockMany_DefaultRegistryOverload_WithSeed_IsDeterministic()
    {
        var firstRun = MockDataExtensions.GenerateMockMany<SeededModel>(
            3,
            configureOptions: options => options.Seed = 4242);

        var secondRun = MockDataExtensions.GenerateMockMany<SeededModel>(
            3,
            configureOptions: options => options.Seed = 4242);

        Verify(firstRun.Count).Equals(3, "Verifies default-registry many overload returns requested count.");

        var firstJson = JsonConvert.SerializeObject(firstRun);
        var secondJson = JsonConvert.SerializeObject(secondRun);
        Verify(firstJson).Equals(secondJson, "Verifies default-registry many overload is deterministic with seed.");
    }

    private sealed class SimpleModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        public DateTime CreatedDate { get; set; }
    }

    private sealed class AliasedModel
    {
        /// <summary>
        /// Gets or sets the email value.
        /// </summary>
        [FakerAlias(Alias.Contact.Email)]
        public string Email { get; set; } = string.Empty;
    }

    private sealed class SeededModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }

    private sealed class OverrideModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }

    private sealed class OverrideModelMockOverride : IMockDataOverride
    {
        /// <summary>
        /// Gets the target type.
        /// </summary>
        public Type TargetType => typeof(OverrideModel);

        /// <summary>
        /// Generates the override instance.
        /// </summary>
        /// <param name="faker">
        /// Faker instance.
        /// </param>
        /// <param name="context">
        /// Generation context.
        /// </param>
        /// <returns>
        /// The generated object.
        /// </returns>
        public object Generate(Faker faker, MockDataGenerationContext context)
        {
            return new OverrideModel
            {
                Id = 777,
                Name = "override-name",
            };
        }
    }
}
