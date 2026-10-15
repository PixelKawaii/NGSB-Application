using NGSB.Models.Maps;
using NGSB.Models.Tables;
using MySql.Data.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace NGSB.Models.Context
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class EmpContext : DbContext
    {
        static EmpContext()
        {
            Database.SetInitializer<EmpContext>(null);
        }

        public EmpContext() : base("Name=DBConnect") 
        { 

        }

        public virtual DbSet<TblPositionModel> tblposition { get; set; }
        public virtual DbSet<TblEmployeesModel> tblemployees { get; set; }
        public virtual DbSet<TblDepartmentModel> tbldepartment { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Configurations.Add(new TblPositionMaps());
            modelBuilder.Configurations.Add(new TblEmployeesMaps());
            modelBuilder.Configurations.Add(new TblDepartmentMaps());
        }


    }
}