using EDI837.Common.Models;
using EDI837.Common.Services;
using EDI837.Data.Repositories;
using EDI837.Services.Tests.Helpers;
using EdiFabric.Core.Model.Edi;
using Microsoft.Extensions.Logging;
using Moq;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;

namespace EDI837.Services.Tests;

[TestFixture]
public class Edi837ParserServicesTests
{
    private static Edi837ParserService CreateSystemUnderTest(
        IEdi837Repository repository,
        IEdiFabricService ediService,
        IFileSystem fileSystem
    )
        => new(
            repository,
            ediService,
            fileSystem,
            Mock.Of<ILogger<Edi837ParserService>>()
        );

    public class When_invoking_service()
    {
        [Test]
        public async Task Then_should_fail_when_invalid_file_path()
        {
            // Arrange
            var invalidFile = new FileInfo(@"C:\BadPath\837.edi");
            var repo = Mock.Of<IEdi837Repository>();
            var ediService = Mock.Of<IEdiFabricService>();

            var fileSystem = new MockFileSystem(
                new Dictionary<string, MockFileData>
                {
                    { @"C:\test\837.edi", new MockFileData(Test837PBuilder.RawEdi) }
                }
            );


            var service = CreateSystemUnderTest(
                repo,
                ediService,
                fileSystem
            );

            // Act
            var result = await service.ParseAsync(invalidFile, CancellationToken.None);

            // Assert
            Assert.Multiple(
                () =>
                {
                    Assert.That(result.IsFailure, Is.True);
                    Assert.That(result.Exception, Is.Not.Null);
                    Assert.That(result.Errors.First(), Does.Contain("Could not find file"));
                }
            );
        }

        [Test]
        public async Task Then_should_parse_file_successfully()
        {
            // Arrange
            var file = new FileInfo(@"C:\test\837.edi"); // This is mocked by IFileSystem, does not need to exist
            var (isa, gs, tx) = Test837PBuilder.CreateValidTransaction(); // Generate test models for GS, ISA, and TS837P
            var expectedSummary = new ParseSummary(
                TransactionId: 1,
                IsDuplicateTransaction: false,
                InsertedClaimsCount: 1,
                DuplicateClaimsCount: 0,
                DuplicatePatientControlNumbers: []
            );
            var mappedTransaction = default(Edi837Transaction?);

            var repo = Mock.Of<IEdi837Repository>();
            Mock.Get(repo)
                .Setup(r => r.SaveTransactionAsync(It.IsAny<Edi837Transaction>(), It.IsAny<CancellationToken>()))
                .Callback<Edi837Transaction, CancellationToken>((t, _) => mappedTransaction = t)
                .ReturnsAsync(expectedSummary);

            var ediService = Mock.Of<IEdiFabricService>();
            Mock.Get(ediService)
                .Setup(svc => svc.ReadAsync(It.IsAny<FileInfo>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([isa, gs, tx]);
            Mock.Get(ediService)
                .Setup(svc => svc.ValidateAsync(It.IsAny<EdiMessage>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());

            var fileSystem = new MockFileSystem(
                new Dictionary<string, MockFileData>
                {
                    { file.FullName, new MockFileData(Test837PBuilder.RawEdi) }
                }
            );
            
            var service = CreateSystemUnderTest(
                repo,
                ediService,
                fileSystem
            );

            // Act
            var result = await service.ParseAsync(file, CancellationToken.None);

            // Assert
            Assert.Multiple(
                () =>
                {
                    var summaries = result.GetValue<IEnumerable<ParseSummary>>();
                    Assert.That(result.IsFailure, Is.False);
                    Assert.That(result.Exception, Is.Null);
                    Assert.That(summaries, Does.Contain(expectedSummary));
                    Assert.That(tx.ST.TransactionSetControlNumber_02, Is.EqualTo(mappedTransaction!.StControlNumber));
                    Assert.That(mappedTransaction.Claims, Has.Count.EqualTo(1));
                }
            );
        }
    }
}
