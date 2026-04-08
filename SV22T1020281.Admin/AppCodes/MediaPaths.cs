namespace SV22T1020281.Admin
{
    /// <summary>
    /// Thư mục lưu ảnh chung (sản phẩm, nhân viên) — thư mục Anh cùng cấp solution, appsettings Anh:Root.
    /// </summary>
    public static class MediaPaths
    {
        public static string ResolveRoot(IWebHostEnvironment env, IConfiguration config)
        {
            var configured = config["Anh:Root"];
            if (string.IsNullOrWhiteSpace(configured))
                configured = Path.Combine("..", "Anh");
            var full = Path.GetFullPath(Path.Combine(env.ContentRootPath, configured));
            Directory.CreateDirectory(Path.Combine(full, "products"));
            Directory.CreateDirectory(Path.Combine(full, "employees"));
            return full;
        }

        public static string ProductsPath(IWebHostEnvironment env, IConfiguration config) =>
            Path.Combine(ResolveRoot(env, config), "products");

        public static string EmployeesPath(IWebHostEnvironment env, IConfiguration config) =>
            Path.Combine(ResolveRoot(env, config), "employees");
    }
}
