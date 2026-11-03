using FluentMigrator;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Security;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Customers;
using Nop.Services.Security;

namespace Nop.Web.Framework.Migrations.UpgradeTo500;

[NopMigration("2026-11-03 12:00:00", "ACL. Pseudo-migration to remove same vendor permissions")]
public class AclMigration : Migration
{
    protected readonly ICustomerService _customerService;
    protected readonly IPermissionService _permissionService;
    protected readonly IRepository<CustomerRole> _customerRoleRepository;
    protected readonly IRepository<PermissionRecord> _permissionRecordRepository;

    public AclMigration(ICustomerService customerService,
        IPermissionService permissionService,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<PermissionRecord> permissionRecordRepository)
    {
        _customerService = customerService;
        _permissionService = permissionService;
        _customerRoleRepository = customerRoleRepository;
        _permissionRecordRepository = permissionRecordRepository;
    }

    public override void Up()
    {
        var vendorRoleId = _customerRoleRepository.Table.OrderBy(cr => cr.Id)
            .Where(cr => cr.SystemName == NopCustomerDefaults.VendorsRoleName)
            .Select(cr => cr.Id).FirstOrDefault();

        var permission = new[]
        {
            StandardPermission.Catalog.PRODUCT_TAGS_VIEW,
            StandardPermission.Catalog.PRODUCT_TAGS_CREATE_EDIT_DELETE,
            StandardPermission.Catalog.FILTER_LEVEL_VALUE_VIEW,
            StandardPermission.Catalog.FILTER_LEVEL_VALUE_CREATE_EDIT_DELETE,
            StandardPermission.Catalog.FILTER_LEVEL_VALUE_IMPORT_EXPORT,
            StandardPermission.Catalog.PRODUCT_ATTRIBUTES_VIEW,
            StandardPermission.Catalog.PRODUCT_ATTRIBUTES_CREATE_EDIT_DELETE
        };

        var permissions = _permissionRecordRepository.Table.Where(pr=>permission.Contains(pr.SystemName)).ToList();

        foreach (var permissionRecord in permissions) 
            _permissionService.DeletePermissionRecordCustomerRoleMappingAsync(permissionRecord.Id, vendorRoleId);
    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}
