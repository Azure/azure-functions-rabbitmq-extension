// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Xunit;

namespace Microsoft.Azure.WebJobs.Extensions.RabbitMQ.LangEndToEndTests.Tests;

public class DockerComposeArgumentsTests
{
    [Theory]
    [InlineData(null, "--build")]
    [InlineData("", "--build")]
    [InlineData("false", "--build")]
    [InlineData("true", "--no-build")]
    [InlineData("TRUE", "--no-build")]
    public void StartUsesRequestedBuildMode(string? prebuiltImages, string expectedOption)
    {
        var arguments = new List<string> { "compose", "--file", "docker-compose.yml" };

        RabbitMQE2EFixture.AddDockerComposeUpArguments(arguments, prebuiltImages);

        Assert.Equal(new[] { "compose", "--file", "docker-compose.yml", "up", "-d", expectedOption }, arguments);
    }

    [Fact]
    public void StartRejectsInvalidBuildMode()
    {
        var arguments = new List<string> { "compose" };

        Assert.Throws<InvalidOperationException>(
            () => RabbitMQE2EFixture.AddDockerComposeUpArguments(arguments, "invalid"));
        Assert.Equal(new[] { "compose" }, arguments);
    }
}
