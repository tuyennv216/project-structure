using Core.Authority.Cases.Permissions;
using Core.Metadata.Names;
using Core.Metadata.Options;
using Pack.Information.Contexts;
using Pack.Information.Entities;
using Pack.Information.Lifecycles;
using static Pack.Information.Lifecycles.CustomerLifecycle;

namespace Pack.Information.Cases.Customers
{
	public class CustomerCreate
	{
		private readonly InfoDb _infoDb;
		private readonly PermissionRequest _permission;
		private readonly IActiveUser _activeUser;
		private readonly CustomerLifecycle _customerLifecycle;

		public CustomerCreate(InfoDb infoDb, PermissionRequest permission, IActiveUser activeUser, CustomerLifecycle customerLifecycle)
		{
			_infoDb = infoDb;
			_permission = permission;
			_activeUser = activeUser;
			_customerLifecycle = customerLifecycle;
		}

		public async Task<bool> CreateAsync(Customer customer)
		{
			var isActionAllowed = _customerLifecycle.IsActionAllowed(customer.Status, ActionNames.Create);
			var isStatusTransitionAllowed = _customerLifecycle.IsStatusTransitionAllowed(customer.Status, CustomerStatus.New);
			if (!isActionAllowed || !isStatusTransitionAllowed) return false;

			var isOwner = customer.Id == _activeUser.UserId;
			var isAdmin = _permission.Request(_activeUser.Permissions, RoleNames.Admin);
			var canCreate = _permission.Request(_activeUser.Permissions, AccessNames.Create, EntityNames.Customer);

			if (!isOwner && !isAdmin && !canCreate) return false;

			customer.Status = CustomerStatus.New;

			await _infoDb.Customers.AddAsync(customer);
			await _infoDb.SaveChangesAsync();
			return true;
		}
	}
}
