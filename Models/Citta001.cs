using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.Models
{
    [Table("citta_001")]
    public class Citta001
    {
        [Key]
        [Column("company_code")] public string? company_code { get; set; }
        [Column("parent_code")] public string? parent_code { get; set; }
        [Column("company_name")] public string? company_name { get; set; }
        [Column("client_id")] public string? client_id { get; set; }
        [Column("client_key")] public string? client_key { get; set; }
        [Column("client_encryted")] public string? client_encryted { get; set; }
        [Column("secret_id")] public string? secret_id { get; set; }
        [Column("secret_key")] public string? secret_key { get; set; }
        [Column("secret_encryted")] public string? secret_encryted { get; set; }
        [Column("token_expire")] public int? token_expire { get; set; }
        [Column("refresh_token")] public string? refresh_token { get; set; }
        [Column("active_status")] public string? active_status { get; set; }
        [Column("server_name")] public string? server_name { get; set; }
        [Column("database_userid")] public string? database_userid { get; set; }
        [Column("database_password")] public string? database_password { get; set; }
        [Column("database_name")] public string? database_name { get; set; }
        [Column("database_key")] public string? database_key { get; set; }
        [Column("user_date")] public string? user_date { get; set; }
        [Column("data_code2")] public string? data_code2 { get; set; }
        [Column("data_code3")] public string? data_code3 { get; set; }
        [Column("data_flag")] public string? data_flag { get; set; }
        [Column("addnotes")] public string? addnotes { get; set; }
        [Column("created_by")] public string? created_by { get; set; }
        [Column("created_date")] public DateTime? created_date { get; set; }
        [Column("modified_by")] public string? modified_by { get; set; }
        [Column("modified_date")] public DateTime? modified_date { get; set; }

    }
    public class VwUser
    {
        public string? type1 { get; set; }
        public string? user_code { get; set; }
        public string? name1 { get; set; }
        public string? user_group { get; set; }
        public string? printer_user { get; set; }
        public string? color_user { get; set; }
        public string? security_date { get; set; }
        public string? date_of_employment { get; set; }
        public string? email_address { get; set; }
        public string? password_user { get; set; }
        public string? password1 { get; set; }
        public string? password2 { get; set; }
        public string? password3 { get; set; }
        public string? password4 { get; set; }
        public string? password5 { get; set; }
        public string? password6 { get; set; }
        public DateTime? password_date { get; set; }
        public string? password_question { get; set; }
        public string? password_answer { get; set; }
        public string? in_flag { get; set; }
        public string? locked_flag { get; set; }
        public int? count_user { get; set; }
        public string? change_flag { get; set; }
        public DateTime? last_login { get; set; }
        public string locked_date { get; set; }
        public string? created_by { get; set; }
        public DateTime? date_created { get; set; }
        public string? amended_by { get; set; }
        public DateTime? date_amended { get; set; }
        public string? self_access { get; set; }

    }
    [Keyless]
    public class RepColumn
    {
        public string? column1 { get; set; }
        public string? column2 { get; set; }
        public string? column3 { get; set; }
        public string? column4 { get; set; }
        public string? column5 { get; set; }
        public string? column6 { get; set; }
        public string? column7 { get; set; }
        public string? column8 { get; set; }
        public string? column9 { get; set; }
        public string? column10 { get; set; }
        public string? column11 { get; set; }
        public string? column12 { get; set; }
        public string? column13 { get; set; }
        public string? column14 { get; set; }
        public string? column15 { get; set; }
        public string? column16 { get; set; }
        public string? column17 { get; set; }
        public string? column18 { get; set; }
        public string? column19 { get; set; }
        public string? column20 { get; set; }
        public string? column21 { get; set; }
        public string? column22 { get; set; }
        public string? column23 { get; set; }
        public string? column24 { get; set; }
        public string? column25 { get; set; }
        public string? column26 { get; set; }
        public string? column27 { get; set; }
        public string? column28 { get; set; }
        public string? column29 { get; set; }
        public string? column30 { get; set; }
        public string? column31 { get; set; }
        public string? column32 { get; set; }
        public string? column33 { get; set; }
        public string? column34 { get; set; }
        public string? column35 { get; set; }
        public string? column36 { get; set; }
        public string? column37 { get; set; }
        public string? column38 { get; set; }
        public string? column39 { get; set; }
        public string? column40 { get; set; }
        public string? colperiod { get; set; }

    }
    [Table("pub_table")]
    public class PubTable
    {
        [Key]
        [Column("userid")] public string? userid { get; set; }
        [Column("name1")] public string? name1 { get; set; }
        [Column("cvalue")] public string? cvalue { get; set; }
        [Column("cvalue1")] public string? cvalue1 { get; set; }
        [Column("cvalue2")] public string? cvalue2 { get; set; }
        [Column("date1")] public DateTime? date1 { get; set; }

    }
    [Table("tab_train_default")]
    public class TabTrainDefault
    {
        [Key]
        [Column("default_code")] public string default_code { get; set; } = "";
        [Column("train_budget")] public string train_budget { get; set; } = "";
        [Column("field1")] public string? field1 { get; set; }
        [Column("field2")] public string? field2 { get; set; }
        [Column("field3")] public string? field3 { get; set; }
        [Column("field4")] public string? field4 { get; set; }
        [Column("field5")] public string? field5 { get; set; }
        [Column("field6")] public string? field6 { get; set; }
        [Column("field7")] public string? field7 { get; set; }
        [Column("field8")] public string? field8 { get; set; }
        [Column("field9")] public string? field9 { get; set; }
        [Column("field10")] public string? field10 { get; set; }
        [Column("field11")] public string? field11 { get; set; }
        [Column("field12")] public string? field12 { get; set; }
        [Column("field13")] public int? field13 { get; set; }
        [Column("field14")] public string? field14 { get; set; }
        [Column("field15")] public string? field15 { get; set; }
        [Column("field16")] public decimal? field16 { get; set; }
        [Column("amended_by")] public string? amended_by { get; set; }
        [Column("date_amended")] public DateTime? date_amended { get; set; }
    }
}