using Core.Identity.Cases.Identities;
using Core.Metadata.Options;
using Microsoft.AspNetCore.Mvc;

namespace Api.Manager.CasesPacks.Identities
{
	[ApiController]
	public partial class IdentityController : ControllerBase
	{
		private readonly IActiveUser _activeUser;
		private readonly IdentityLogin _identityLogin;
		private readonly IdentityLoginFake _identityLoginFake;
		private readonly IdentityLogout _identityLogout;

		public IdentityController(
			IActiveUser activeUser,
			IdentityLogin identityLogin,
			IdentityLoginFake identityLoginFake,
			IdentityLogout identityLogout)
		{
			_activeUser = activeUser;
			_identityLogin = identityLogin;
			_identityLoginFake = identityLoginFake;
			_identityLogout = identityLogout;
		}
	}
}
