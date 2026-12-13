// Copyright (c) Heribert Gasparoli. SPDX-License-Identifier: AGPL-3.0-only

/**
 * HTTP-level tests for KlaraConnectorController (api/backend/KlaraConnector): every route answers 401 without a
 * token and 403 (never 401) for a planner or a supervisor, because only the Admin holds CanSendPayrollToKlara.
 * No test authenticates as Admin, so no request reaches a handler and nothing can call KLARA.
 */

namespace Klacks.ApiTest.KlaraConnector;

[TestFixture]
public class KlaraConnectorControllerTests : ApiTestBase
{
    private const string BaseRoute = "/api/backend/KlaraConnector";

    private static readonly (string Method, string Path)[] Routes =
    [
        ("GET", "settings"),
        ("PUT", "settings"),
        ("DELETE", "api-key"),
        ("POST", "test-connection"),
        ("POST", "preview"),
        ("POST", "send"),
        ("GET", "run/6f0c5a52-31b8-4d5e-9a40-1c2f6b7d8e90"),
        ("GET", "ledger/open"),
        ("POST", "ledger/6f0c5a52-31b8-4d5e-9a40-1c2f6b7d8e90/resolve"),
    ];

    [Test]
    public async Task EveryRoute_WithoutToken_Returns401()
    {
        foreach (var (method, path) in Routes)
        {
            var response = await SendAsync(method, path);

            response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized, $"{method} {path}");
        }
    }

    [TestCase(Roles.User)]
    [TestCase(Roles.Authorised)]
    public async Task EveryRoute_WithoutTheKlaraRight_Returns403(string role)
    {
        AuthorizeAs(role);

        foreach (var (method, path) in Routes)
        {
            var response = await SendAsync(method, path);

            response.StatusCode.ShouldBe(HttpStatusCode.Forbidden, $"{method} {path}");
        }
    }

    private Task<HttpResponseMessage> SendAsync(string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), $"{BaseRoute}/{path}");
        if (method is "PUT" or "POST")
        {
            request.Content = JsonContent.Create(new { });
        }

        return Client.SendAsync(request);
    }
}
