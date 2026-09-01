using core.Services;
using csdl.web.Services;
using csdl.web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//// Đang ky service 
//builder.Services.AddTransient<ProductService_I, ProductService>();
//builder.Services.AddTransient<Product_CatService_I, Product_CatService>();

// Đăng ký service riêng trong file extension
builder.Services.AddMyServices();

// Neu co session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// Neu co HttpContext
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession();   // neu dung session

// Route mac dinh
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

