using Core.Authority.Cases.Permissions;
using Core.Identity.Contexts;
using Core.Identity.Logics;
using Core.Identity.Metadata.Status;
using Core.Metadata.Configurations;
using Core.Metadata.Names;
using Core.Metadata.Results;
using Microsoft.Extensions.Options;

namespace Core.Identity.Cases.Identities
{
	public class IdentityLoginFake
	{
		private readonly IdentityDb _identityDb;
		private readonly JwtSettings _jwtSettings;
		private readonly PermissionGet _permissionGet;

		public IdentityLoginFake(IdentityDb identityDb, IOptions<JwtSettings> jwtOptions, PermissionGet permissionGet)
		{
			_identityDb = identityDb;
			_jwtSettings = jwtOptions.Value;
			_permissionGet = permissionGet;
		}

		public async Task<CodeResult> LoginAsync(string email, string password, string device, string passcode)
		{
			var userPermissions = new string[] { "ADMIN" };

			var tokenClaims = new Dictionary<string, object>
			{
				[ClaimNames.UserId] = "123456",
				[ClaimNames.Email] = "admin@abc.com",
				[ClaimNames.Permissions] = userPermissions,
			};
			var tokenExpiredAt = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpireMinutes);
			string token = Tokens.GenerateToken(_jwtSettings, tokenClaims, tokenExpiredAt);

			var refreshTokenClaims = new Dictionary<string, object>();
			var refreshTokenExpiredAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDays);
			string refreshToken = Tokens.GenerateToken(_jwtSettings, refreshTokenClaims, refreshTokenExpiredAt);

			return new CodeResult
			{
				Code = LoginStatus.Ok,
				Data = new { Token = token, RefreshToken = refreshToken }
			};
		}
	}
}
