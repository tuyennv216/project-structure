using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pack.Information.Cases.Customers;
using Pack.Information.Contexts;
using Pack.Information.Lifecycles;

namespace Pack.Information.Configs
{
	public static class InfoServiceExtensions
	{
		public static IServiceCollection AddInfoPackage(this IServiceCollection services, string connectionString)
		{
			// Đăng ký DbContext
			services.AddDbContext<InfoDb>(options => options.UseNpgsql(connectionString));

			// Đăng ký Lifecycle
			services.AddSingleton<CustomerLifecycle>();
			services.AddSingleton<WorkerLifecycle>();
			services.AddSingleton<WorkshopLifecycle>();

			// Đăng ký Service nghiệp vụ
			services.AddScoped<CustomerApprove>();
			services.AddScoped<CustomerCreate>();
			services.AddScoped<CustomerModify>();
			services.AddScoped<CustomerRead>();
			services.AddScoped<CustomerReadPagination>();

			return services;
		}
	}
}
