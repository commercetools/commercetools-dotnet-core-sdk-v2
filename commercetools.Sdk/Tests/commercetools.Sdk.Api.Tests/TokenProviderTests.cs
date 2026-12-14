using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using commercetools.Base.Client;
using commercetools.Base.Client.Domain;
using commercetools.Base.Client.Tokens;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace commercetools.Sdk.Api.Tests
{
    public class TokenProviderTests
    {
        private readonly ITestOutputHelper _testOutputHelper;

        public TokenProviderTests(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
        }

        class TestTokenStoreManager : ITokenStoreManager
        {
            public Token Token { get; set; }
            public void ClearToken()
            {
                throw new System.NotImplementedException();
            }
        }

        class TestHandler : HttpMessageHandler
        {
            public int Called { get; private set; }
            public String lastUrl { get; private set; }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Called++;
                lastUrl = request.RequestUri.ToString();
                return await Task.Run(() => CannedResponse(), cancellationToken).ConfigureAwait(false);
            }

            private HttpResponseMessage CannedResponse()
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"access_token\": \"abc\", \"expires_in\": 3600}")
                };
            }
        }

        [Fact]
        public async void expiredTokens()
        {
            var configuration = new ConfigurationBuilder().
                AddJsonFile("appsettings.test.json", true).
                Build();

            var s = new ServiceCollection();
            var p = s.BuildServiceProvider();

            var factory = p.GetService<IHttpClientFactory>();

            var tokenManager = new InMemoryTokenStoreManager();
            var testHandler = new TestHandler();
            var provider = new ClientCredentialsTokenProvider(
                configuration.GetSection("Test1").Get<ClientConfiguration>(),
                new HttpClient(testHandler),
                tokenManager,
                new TokenSerializerService(),
                "http://auth.commercetools.com/oauth/token"
            );

            var token = await provider.GetToken();

            Assert.NotNull(token);
            Assert.Equal(1, testHandler.Called);
            Assert.Equal("http://auth.commercetools.com/oauth/token", testHandler.lastUrl);
            token = await provider.GetToken();
            Assert.Equal(1, testHandler.Called);

            tokenManager.Token.ExpiresIn = 1;
            token = await provider.GetToken();
            Assert.Equal(2, testHandler.Called);
            Assert.Equal("http://auth.commercetools.com/oauth/token", testHandler.lastUrl);


            var r = new Random();
            var taskList = new Task[1000000];

            for (int i = 0; i < 1000000; i++)
            {
                tokenManager.Token.ExpiresIn = r.Next(500);
                taskList[i] = provider.GetToken();
            }
            Task.WaitAll(taskList, TimeSpan.FromSeconds(3));

            token = await provider.GetToken();
            Assert.NotNull(token);
        }

        class FailingOnceHandler : HttpMessageHandler
        {
            private int _called;

            public int Called => _called;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                if (Interlocked.Increment(ref _called) == 1)
                {
                    throw new TaskCanceledException("simulated timeout");
                }

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"access_token\": \"abc\", \"expires_in\": 3600}")
                });
            }
        }

        private static ClientCredentialsTokenProvider CreateProvider(HttpMessageHandler handler, ITokenStoreManager tokenManager)
        {
            return new ClientCredentialsTokenProvider(
                new ClientConfiguration { ClientId = "id", ClientSecret = "secret" },
                new HttpClient(handler),
                tokenManager,
                new TokenSerializerService(),
                "http://auth.commercetools.com/oauth/token"
            );
        }

        [Fact]
        public async Task recoversAfterFailedTokenRequest()
        {
            var handler = new FailingOnceHandler();
            var provider = CreateProvider(handler, new InMemoryTokenStoreManager());

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => provider.GetToken());
            Assert.Equal(1, handler.Called);

            var token = await provider.GetToken();

            Assert.Equal("abc", token.AccessToken);
            Assert.Equal(2, handler.Called);
        }

        [Fact]
        public async Task recoversAfterFailedTokenRefresh()
        {
            var handler = new FailingOnceHandler();
            var tokenManager = new InMemoryTokenStoreManager();
            tokenManager.Token = new Token { AccessToken = "old", ExpiresIn = 1 };
            var provider = CreateProvider(handler, tokenManager);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => provider.GetToken());
            Assert.Equal(1, handler.Called);

            var token = await provider.GetToken();

            Assert.Equal("abc", token.AccessToken);
            Assert.Equal(2, handler.Called);
        }

        class PendingHandler : HttpMessageHandler
        {
            private readonly TaskCompletionSource<HttpResponseMessage> _response = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            private int _called;

            public int Called => _called;

            public void Respond()
            {
                _response.SetResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"access_token\": \"abc\", \"expires_in\": 3600}")
                });
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Interlocked.Increment(ref _called);
                return _response.Task;
            }
        }

        [Fact]
        public async Task concurrentCallsShareOneTokenRequest()
        {
            var handler = new PendingHandler();
            var provider = CreateProvider(handler, new InMemoryTokenStoreManager());

            var calls = Enumerable.Range(0, 50).Select(_ => provider.GetToken()).ToArray();

            Assert.Equal(1, handler.Called);
            Assert.All(calls, call => Assert.False(call.IsCompleted));

            handler.Respond();
            var tokens = await Task.WhenAll(calls);

            Assert.All(tokens, token => Assert.Equal("abc", token.AccessToken));
            Assert.Equal(1, handler.Called);
        }
    }
}