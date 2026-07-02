// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using FluentAssertions;
using IdentityServer4.Models;
using IdentityServer4.Stores.Serialization;
using Xunit;

namespace IdentityServer.UnitTests.Stores.Serialization
{
    public class PersistentGrantSerializerTests
    {
        private readonly PersistentGrantSerializer _subject = new PersistentGrantSerializer();

        [Fact]
        public void Serialize_refresh_token_should_ignore_readonly_computed_properties()
        {
            var refreshToken = new RefreshToken
            {
                AccessToken = new Token()
            };

            var json = _subject.Serialize(refreshToken);

            json.Should().Contain(@"""AccessToken"":");
            json.Should().NotContain(@"""Subject"":");
            json.Should().NotContain(@"""SubjectId"":");
            json.Should().NotContain(@"""SessionId"":");
            json.Should().NotContain(@"""Scopes"":");
        }

        [Fact]
        public void Deserialize_authorization_code_should_read_newtonsoft_persisted_json()
        {
            var json = @"{
  ""CreationTime"": ""2024-01-02T03:04:05Z"",
  ""Lifetime"": 300,
  ""ClientId"": ""mvc"",
  ""Subject"": {
    ""AuthenticationType"": ""idsrv"",
    ""Claims"": [
      {
        ""Type"": ""sub"",
        ""Value"": ""123"",
        ""ValueType"": ""http://www.w3.org/2001/XMLSchema#string""
      },
      {
        ""Type"": ""name"",
        ""Value"": ""Alice"",
        ""ValueType"": ""http://www.w3.org/2001/XMLSchema#string""
      }
    ]
  },
  ""IsOpenId"": true,
  ""RequestedScopes"": [""openid"", ""profile""],
  ""RedirectUri"": ""https://client.example.com/callback"",
  ""Nonce"": ""nonce"",
  ""StateHash"": ""state-hash"",
  ""WasConsentShown"": true,
  ""SessionId"": ""session-1"",
  ""CodeChallenge"": ""challenge"",
  ""CodeChallengeMethod"": ""S256"",
  ""Description"": ""device"",
  ""Properties"": {
    ""tenant"": ""mobwiz""
  }
}";

            var code = _subject.Deserialize<AuthorizationCode>(json);

            code.ClientId.Should().Be("mvc");
            code.Subject.Identity.AuthenticationType.Should().Be("idsrv");
            code.Subject.Claims.Should().Contain(x => x.Type == "sub" && x.Value == "123");
            code.RequestedScopes.Should().BeEquivalentTo("openid", "profile");
            code.Properties.Should().Contain("tenant", "mobwiz");
        }

        [Fact]
        public void Deserialize_refresh_token_should_read_newtonsoft_persisted_json()
        {
            var json = @"{
  ""CreationTime"": ""2024-01-02T03:04:05Z"",
  ""Lifetime"": 3600,
  ""ConsumedTime"": null,
  ""AccessToken"": {
    ""AllowedSigningAlgorithms"": [],
    ""Confirmation"": null,
    ""Audiences"": [""api""],
    ""Issuer"": ""https://issuer.example.com"",
    ""CreationTime"": ""2024-01-02T03:04:05Z"",
    ""Lifetime"": 3600,
    ""Type"": ""access_token"",
    ""ClientId"": ""mobile"",
    ""AccessTokenType"": 0,
    ""Description"": ""device"",
    ""Claims"": [
      {
        ""Type"": ""sub"",
        ""Value"": ""123"",
        ""ValueType"": ""http://www.w3.org/2001/XMLSchema#string""
      },
      {
        ""Type"": ""sid"",
        ""Value"": ""session-1"",
        ""ValueType"": ""http://www.w3.org/2001/XMLSchema#string""
      },
      {
        ""Type"": ""scope"",
        ""Value"": ""api.read"",
        ""ValueType"": ""http://www.w3.org/2001/XMLSchema#string""
      }
    ],
    ""Version"": 4,
    ""SubjectId"": ""123"",
    ""SessionId"": ""session-1"",
    ""Scopes"": [""api.read""]
  },
  ""Subject"": {
    ""AuthenticationType"": ""idsrv"",
    ""Claims"": [
      {
        ""Type"": ""sub"",
        ""Value"": ""123"",
        ""ValueType"": ""http://www.w3.org/2001/XMLSchema#string""
      }
    ]
  },
  ""Version"": 4,
  ""ClientId"": ""mobile"",
  ""SubjectId"": ""123"",
  ""SessionId"": ""session-1"",
  ""Description"": ""device"",
  ""Scopes"": [""api.read""]
}";

            var token = _subject.Deserialize<RefreshToken>(json);

            token.ClientId.Should().Be("mobile");
            token.SubjectId.Should().Be("123");
            token.SessionId.Should().Be("session-1");
            token.Scopes.Should().BeEquivalentTo("api.read");
            token.AccessToken.Audiences.Should().Contain("api");
        }
    }
}
