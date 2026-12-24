using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using PublicAccount.Models;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Entity.Infrastructure;

namespace PublicAccount.Context
{
    public class PublicAccountContext : DbContext
    {
        public PublicAccountContext() : base ("PublicAccContext")
        {

        }

        public DbSet<Divisions> Division { get; set; }

        public DbSet<Departments> Department { get; set; }


        public DbSet<Authorizers> Authorizer { get; set; }

        public DbSet<AuthDivDeptInfo> AuthDivDeptInfo { get; set; }

        public DbSet<SignatureFilesInfo> SignatureFilesInfo { get; set; }

        public DbSet<PermDDInfo> PermDDInfo { get; set; }

        public DbSet<PermissionKeyForAuthorizer> PermissionKeyForAuthorizer { get; set; }

        public DbSet<SystemUserAdmin> SystemUsersAdmin { get; set; }

        public DbSet<LogSystem> LoggingSystem { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
   
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }

    }
}