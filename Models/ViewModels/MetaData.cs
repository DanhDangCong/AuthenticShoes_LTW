using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    [MetadataType(typeof(CategoryMetadata))]
    public partial class Category
    {

    }

    public class CategoryMetadata
    {
        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên danh mục không được vượt quá 50 ký tự")]
        public string CategoryName { get; set; }
    }

    public class BrandMetadata
    {
        [Required(ErrorMessage = "Tên thương hiệu là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên thương hiệu không được vượt quá 50 ký tự")]
        public string BrandName { get; set; }
    }

    [MetadataType(typeof(UserMetadata))]
    public partial class User
    {
    }

    public class UserMetadata
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [StringLength(10, ErrorMessage = "Tên đăng nhập tối đa 10 ký tự")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải ít nhất 6 ký tự")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$",
            ErrorMessage = "Mật khẩu phải gồm chữ và số")]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "Vai trò không được để trống")]
        public string UserRole { get; set; }
    }

    [MetadataType(typeof(CustomerMetadata))]
    public partial class Customer
    {
    }

    public class CustomerMetadata
    {
        [Required(ErrorMessage = "Số điện thoại không được bỏ trống")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải đúng 10 số")]
        public string Phone { get; set; }
    }
}