using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
namespace corenew.Models
{
    public class product
    {
        [Key]
        public int pro_id { get; set; }
     public string  pro_name { get; set; }
    public   string pro_image  {get;set;}
    public string pro_des  {get; set;}

	public int pro_price { get; set; }
	
    }
}
