using Core.Authority.Cases.Permissions;
using Core.Metadata.Names;
using Core.Metadata.Options;
using Pack.Information.Contexts;
using Pack.Information.Lifecycles;
using static Pack.Information.Lifecycles.CustomerLifecycle;

namespace Pack.Information.Cases.Customers
{
	public class CustomerApprove
	{
		private readonly InfoDb _infoDb;
		private readonly PermissionRequest _permission;
		private readonly IActiveUser _activeUser;
		private readonly CustomerLifecycle _customerLifecycle;

		public CustomerApprove(InfoDb infoDb, PermissionRequest permission, IActiveUser activeUser, CustomerLifecycle customerLifecycle)
		{
			_infoDb = infoDb;
			_permission = permission;
			_activeUser = activeUser;
			_customerLifecycle = customerLifecycle;
		}

		public async Task<bool> ApproveAsync(Guid customerId)
		{
			var isAdmin = _permission.Request(_activeUser.Permissions, RoleNames.Admin);
			var canApprove = _permission.Request(_activeUser.Permissions, AccessNames.Approve, EntityNames.Customer);

			if (!isAdmin && !canApprove) return false;

			var customerEntity = await _infoDb.Customers.FindAsync(customerId);

			if (customerEntity == null) return false;

			var isActionAllowed = _customerLifecycle.IsActionAllowed(customerEntity.Status, ActionNames.Create);
			var isStatusTransitionAllowed = _customerLifecycle.IsStatusTransitionAllowed(customerEntity.Status, CustomerStatus.Ok);
			if (!isActionAllowed || !isStatusTransitionAllowed) return false;

			customerEntity.Status = CustomerStatus.Ok;

			_infoDb.Customers.Update(customerEntity);
			await _infoDb.SaveChangesAsync();
			return true;
		}
	}
}
