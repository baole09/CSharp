using System.Text;
namespace StoreLab.Data;
public class ImageStorage
{
    private readonly IWebHostEnvironment _env;
    public ImageStorage(IWebHostEnvironment env) => _env = env;
    public async Task<string> SaveAsync(IFormFile file)
    {
        if (file.Length is < 1 or > 5242880) throw new InvalidDataException("Ảnh phải từ 1 B đến 5 MB.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        string mime = ext switch { ".jpg" or ".jpeg" => "image/jpeg", ".png" => "image/png", ".webp" => "image/webp", _ => "" };
        if (mime.Length == 0 || !string.Equals(mime, file.ContentType, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Chỉ nhận ảnh JPG, PNG, WebP.");
        byte[] header = new byte[12];
        await using (var input = file.OpenReadStream())
        {
            var count = 0;
            while (count < header.Length)
            {
                int n = await input.ReadAsync(header.AsMemory(count, header.Length-count));
                if (n == 0) break;
                count += n;
            }
        }
        bool valid = ext switch
        {
            ".jpg" or ".jpeg" => header[0]==255 && header[1]==216 && header[2]==255,
            ".png" => header.Take(8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}),
            ".webp" => Encoding.ASCII.GetString(header,0,4)=="RIFF" && Encoding.ASCII.GetString(header,8,4)=="WEBP",
            _ => false
        };
        if (!valid) throw new InvalidDataException("Nội dung tệp không đúng định dạng ảnh.");
        string dir = Path.Combine(_env.WebRootPath,"images","uploads");
        Directory.CreateDirectory(dir);
        string name = $"{Guid.NewGuid():N}{ext}";
        string path=Path.Combine(dir,name);
        try
        {
            await using var output = new FileStream(path,FileMode.CreateNew);
            await file.CopyToAsync(output);
        }
        catch { File.Delete(path); throw; }
        return "/images/uploads/" + name;
    }
    public void Delete(string? url)
    {
        if (url is null || !url.StartsWith("/images/uploads/",StringComparison.Ordinal)) return;
        string name = url["/images/uploads/".Length..];
        if (Path.GetFileName(name)!=name) return;
        // Dọn dẹp tệp là best effort sau khi dữ liệu đã được ghi thành công.
        try { File.Delete(Path.Combine(_env.WebRootPath,"images","uploads",name)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { /* Ảnh mồ côi có thể được dọn sau; dữ liệu DB vẫn hợp lệ. */ }
    }
}
