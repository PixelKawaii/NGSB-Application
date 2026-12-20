using MySql.Data.EntityFramework;
using NGSB.Models.Maps;
using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace NGSB.Models.Context
{

    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class NGSB_Context : DbContext
    {

        static NGSB_Context()
        {
            Database.SetInitializer<NGSB_Context>(null);
        }

        public NGSB_Context() : base("Name=DBConnect")
        {

        }

        public virtual DbSet<Tbl_users_Model> tbl_users {  get; set; }
        public virtual DbSet<Tbl_account_category_Model> tbl_account_categories { get; set; }
        public virtual DbSet<Tbl_user_accounts_Model> tbl_user_accounts { get; set; }
        public virtual DbSet<Tbl_transaction_Model> tbl_transaction { get; set; }
        public virtual DbSet<Tbl_roles_Model> tbl_roles { get; set; }
        public virtual DbSet<Tbl_banks_Model> tbl_banks { get; set; }
        public virtual DbSet<Tbl_transaction_types_Model> tbl_transaction_types { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new Tbl_users_Map());
            modelBuilder.Configurations.Add(new Tbl_account_category_Maps());
            modelBuilder.Configurations.Add(new Tbl_user_account_Maps());
            modelBuilder.Configurations.Add(new Tbl_transaction_Maps());
            modelBuilder.Configurations.Add(new Tbl_roles_Map());
            modelBuilder.Configurations.Add(new Tbl_banks_Maps());
            modelBuilder.Configurations.Add(new Tbl_transaction_types_Maps());
        }

    }
}