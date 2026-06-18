using CoffeeManagement.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

// 👇 THÊM ALIAS để tránh conflict với System.IO.File
using IOFile = System.IO.File;

namespace CoffeeManagement.API.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<UserController> _logger;
        private readonly string _webRootPath;

        public UserController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env, ILogger<UserController> logger)
        {
            _userManager = userManager;
            _env = env;
            _logger = logger;

            // 👇 FIX: ĐẢM BẢO WebRootPath LUÔN CÓ GIÁ TRỊ
            _webRootPath = _env.WebRootPath;
            if (string.IsNullOrEmpty(_webRootPath))
            {
                _webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
                _logger.LogInformation($"🔄 Using fallback WebRootPath: {_webRootPath}");
            }

            // Đảm bảo thư mục tồn tại
            EnsureDirectoriesExist();
        }

        private void EnsureDirectoriesExist()
        {
            var apiAvatarsDir = Path.Combine(_webRootPath, "img", "avatars");

            if (!Directory.Exists(apiAvatarsDir))
            {
                Directory.CreateDirectory(apiAvatarsDir);
                _logger.LogInformation($"📁 Created API avatars directory: {apiAvatarsDir}");
            }

            _logger.LogInformation($"✅ API Dir exists: {Directory.Exists(apiAvatarsDir)}");
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                _logger.LogInformation("🔐 [UserController] GetProfile called");

                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                _logger.LogInformation($"🔐 User claims - Email: {userEmail}");

                if (string.IsNullOrEmpty(userEmail))
                {
                    _logger.LogWarning("❌ [UserController] User email is null or empty - Unauthorized");
                    return Unauthorized(new { message = "User email not found in token" });
                }

                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user == null)
                {
                    _logger.LogWarning($"❌ [UserController] User not found for email: {userEmail}");
                    return Unauthorized(new { message = "User not found" });
                }

                _logger.LogInformation($"✅ [UserController] Found user: {user.Email}, {user.FullName}");

                return Ok(new
                {
                    email = user.Email,
                    fullName = user.FullName,
                    ngaySinh = user.NgaySinh?.ToString("yyyy-MM-dd"),
                    gioiTinh = user.GioiTinh,
                    diaChi = user.DiaChi,
                    phoneNumber = user.PhoneNumber,
                    diemTichLuy = user.DiemTichLuy,
                    avatarUrl = user.AvatarUrl
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [UserController] Error in GetProfile");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            try
            {
                _logger.LogInformation("🔐 [UserController] UpdateProfile called");

                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(userEmail))
                    return Unauthorized(new { message = "User email not found in token" });

                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user == null)
                    return Unauthorized(new { message = "User not found" });

                _logger.LogInformation($"📥 Received: Name={model.FullName}, Phone={model.PhoneNumber}, NgaySinh={model.NgaySinh}, NgaySinhString={model.NgaySinhString}");

                if (!string.IsNullOrEmpty(model.FullName))
                    user.FullName = model.FullName;

                if (!string.IsNullOrEmpty(model.PhoneNumber))
                    user.PhoneNumber = model.PhoneNumber;

                if (model.NgaySinh.HasValue)
                {
                    user.NgaySinh = model.NgaySinh.Value;
                }
                else if (!string.IsNullOrEmpty(model.NgaySinhString))
                {
                    if (DateTime.TryParse(model.NgaySinhString, out DateTime parsedDate))
                    {
                        user.NgaySinh = parsedDate;
                    }
                }

                if (!string.IsNullOrEmpty(model.GioiTinh))
                    user.GioiTinh = model.GioiTinh;

                if (!string.IsNullOrEmpty(model.DiaChi))
                    user.DiaChi = model.DiaChi;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"✅ [UserController] Profile updated for user: {userEmail}");

                    return Ok(new
                    {
                        message = "✅ Cập nhật profile thành công!",
                        fullName = user.FullName,
                        phoneNumber = user.PhoneNumber,
                        ngaySinh = user.NgaySinh?.ToString("yyyy-MM-dd"),
                        gioiTinh = user.GioiTinh,
                        diaChi = user.DiaChi
                    });
                }
                else
                {
                    _logger.LogError($"❌ [UserController] Update failed: {string.Join(", ", result.Errors)}");
                    return BadRequest(new
                    {
                        message = "❌ Lỗi khi cập nhật profile",
                        errors = result.Errors.Select(e => e.Description)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [UserController] Error in UpdateProfile");
                return StatusCode(500, new
                {
                    message = "❌ Lỗi server khi cập nhật profile",
                    error = ex.Message
                });
            }
        }

        [HttpPost("upload-avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            try
            {
                Console.WriteLine("=== 🚀 UPLOAD AVATAR (SIMPLE VERSION) ===");

                // 1. Kiểm tra user
                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user == null)
                    return Unauthorized(new { message = "User not found" });

                Console.WriteLine($"🔐 User: {userEmail}, ID: {user.Id}");

                // 2. Validation file
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "Không có file được upload." });

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                    return BadRequest(new { message = "Chỉ chấp nhận file ảnh (jpg, jpeg, png, gif)" });

                if (file.Length > 5 * 1024 * 1024)
                    return BadRequest(new { message = "File quá lớn. Tối đa 5MB." });

                Console.WriteLine($"📄 File: {file.FileName}, Size: {file.Length} bytes");

                // 3. Đường dẫn
                Console.WriteLine($"📁 API WebRootPath: {_webRootPath}");

                // 4. Tạo thư mục nếu chưa tồn tại
                var apiAvatarsFolder = Path.Combine(_webRootPath, "img", "avatars");
                EnsureDirectoryExists(apiAvatarsFolder, "API");

                // 5. Tạo tên file và đường dẫn
                var fileName = $"{user.Id}_{Guid.NewGuid()}{fileExtension}";
                var apiFilePath = Path.Combine(apiAvatarsFolder, fileName);

                Console.WriteLine($"💾 API File Path: {apiFilePath}");

                // 6. 👇 XÓA AVATAR CŨ NẾU CÓ
                await DeleteOldAvatarIfExists(user);

                // 7. LƯU FILE VÀO API
                try
                {
                    using (var stream = new FileStream(apiFilePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    Console.WriteLine("✅ File saved to API");

                    // Kiểm tra file đã lưu - SỬA: Dùng IOFile thay vì File
                    if (!IOFile.Exists(apiFilePath))
                    {
                        Console.WriteLine($"❌ CRITICAL: File not found in API after save!");
                        return StatusCode(500, new { message = "File was not saved on API server" });
                    }

                    var fileInfo = new FileInfo(apiFilePath);
                    Console.WriteLine($"✅ API File verified: {fileInfo.Length} bytes");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ API File save error: {ex.Message}");
                    return StatusCode(500, new { message = "Cannot save file to API: " + ex.Message });
                }

                // 8. CẬP NHẬT DATABASE
                var avatarUrl = $"/img/avatars/{fileName}";
                user.AvatarUrl = avatarUrl;

                var updateResult = await _userManager.UpdateAsync(user);
                if (updateResult.Succeeded)
                {
                    Console.WriteLine($"✅ DATABASE UPDATED: {avatarUrl}");
                    Console.WriteLine($"🌐 AVATAR URL: https://localhost:7074{avatarUrl}");

                    return Ok(new
                    {
                        avatarUrl = avatarUrl,
                        message = "✅ Upload ảnh đại diện thành công!",
                        fullUrl = $"https://localhost:7074{avatarUrl}"
                    });
                }
                else
                {
                    Console.WriteLine($"❌ Database update failed: {string.Join(", ", updateResult.Errors)}");

                    // Xóa file đã lưu nếu update database thất bại - SỬA: Dùng IOFile
                    if (IOFile.Exists(apiFilePath))
                    {
                        IOFile.Delete(apiFilePath);
                    }

                    return BadRequest(new { message = "Lỗi cập nhật database" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ UPLOAD FAILED: {ex.Message}");
                Console.WriteLine($"❌ StackTrace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Upload failed: " + ex.Message });
            }
        }

        private void EnsureDirectoryExists(string path, string type)
        {
            if (!Directory.Exists(path))
            {
                try
                {
                    Directory.CreateDirectory(path);
                    Console.WriteLine($"✅ Created {type} directory: {path}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Cannot create {type} directory {path}: {ex.Message}");
                }
            }
        }

        private async Task DeleteOldAvatarIfExists(ApplicationUser user)
        {
            if (!string.IsNullOrEmpty(user.AvatarUrl))
            {
                var oldFileName = Path.GetFileName(user.AvatarUrl);
                if (!string.IsNullOrEmpty(oldFileName))
                {
                    var oldApiFilePath = Path.Combine(_webRootPath, "img", "avatars", oldFileName);

                    // Xóa file API - SỬA: Dùng IOFile
                    if (IOFile.Exists(oldApiFilePath))
                    {
                        try
                        {
                            IOFile.Delete(oldApiFilePath);
                            Console.WriteLine($"🗑️ Deleted old API file: {oldApiFilePath}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Cannot delete old API file: {ex.Message}");
                        }
                    }
                }
            }
        }

        [HttpGet("test-simple")]
        public IActionResult TestSimple()
        {
            var testPath = Path.Combine(_webRootPath, "img", "test.txt");

            try
            {
                // SỬA: Dùng IOFile thay vì File
                IOFile.WriteAllText(testPath, "test content");
                var exists = IOFile.Exists(testPath);
                IOFile.Delete(testPath);

                return Ok(new
                {
                    success = true,
                    webRootPath = _webRootPath,
                    canWrite = exists
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    error = ex.Message,
                    webRootPath = _webRootPath
                });
            }
        }

        [HttpDelete("remove-avatar")]
        public async Task<IActionResult> RemoveAvatar()
        {
            try
            {
                _logger.LogInformation("🔐 [UserController] RemoveAvatar called");

                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(userEmail))
                    return Unauthorized(new { message = "User email not found in token" });

                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user == null)
                    return Unauthorized(new { message = "User not found" });

                // 👇 XÓA FILE AVATAR CŨ NẾU CÓ
                await DeleteOldAvatarIfExists(user);

                // 👇 SET AVATAR URL VỀ NULL
                user.AvatarUrl = null;
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"✅ Avatar removed for user: {userEmail}");
                    return Ok(new { message = "✅ Đã xóa ảnh đại diện!" });
                }
                else
                {
                    _logger.LogError($"❌ Failed to remove avatar: {string.Join(", ", result.Errors)}");
                    return BadRequest(new
                    {
                        message = "❌ Lỗi khi xóa ảnh đại diện",
                        errors = result.Errors.Select(e => e.Description)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [UserController] RemoveAvatar failed");
                return StatusCode(500, new
                {
                    message = "❌ Lỗi server khi xóa ảnh",
                    error = ex.Message
                });
            }
        }

        [HttpGet("debug-paths")]
        public IActionResult DebugPaths()
        {
            var paths = new
            {
                apiWebRootPath = _webRootPath,
                apiAvatarsDir = Path.Combine(_webRootPath, "img", "avatars"),
                apiDirExists = Directory.Exists(Path.Combine(_webRootPath, "img", "avatars")),
                currentDirectory = Environment.CurrentDirectory,
                solutionRoot = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.FullName
            };

            // Thử tạo test file - SỬA: Dùng IOFile
            var testFilePath = Path.Combine(_webRootPath, "test-debug.txt");
            try
            {
                IOFile.WriteAllText(testFilePath, $"Debug test - {DateTime.Now}");
                var canWrite = IOFile.Exists(testFilePath);
                if (canWrite) IOFile.Delete(testFilePath);

                return Ok(new
                {
                    paths = paths,
                    canWriteToApi = canWrite,
                    testFilePath = testFilePath
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    paths = paths,
                    canWriteToApi = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("debug-file/{fileName}")]
        public IActionResult DebugFile(string fileName)
        {
            try
            {
                var apiFilePath = Path.Combine(_webRootPath, "img", "avatars", fileName);
                var relativePath = $"img/avatars/{fileName}";
                var physicalPath = Path.Combine(_webRootPath, relativePath);

                var result = new
                {
                    fileName = fileName,
                    apiFilePath = apiFilePath,
                    physicalPath = physicalPath,
                    // SỬA: Dùng IOFile thay vì File
                    apiFileExists = IOFile.Exists(apiFilePath),
                    physicalFileExists = IOFile.Exists(physicalPath),
                    apiFileSize = IOFile.Exists(apiFilePath) ? new FileInfo(apiFilePath).Length : 0,
                    apiAvatarsDir = Path.Combine(_webRootPath, "img", "avatars"),
                    apiDirExists = Directory.Exists(Path.Combine(_webRootPath, "img", "avatars")),
                    webRootPath = _webRootPath,
                    currentDir = Environment.CurrentDirectory,
                    avatarUrl = $"/img/avatars/{fileName}",
                    fullUrl = $"https://localhost:7074/img/avatars/{fileName}"
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("check-avatar-exists")]
        public async Task<IActionResult> CheckAvatarExists()
        {
            try
            {
                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user == null) return Unauthorized();

                if (string.IsNullOrEmpty(user.AvatarUrl))
                {
                    return Ok(new
                    {
                        hasAvatar = false,
                        message = "No avatar set",
                        userEmail = userEmail
                    });
                }

                var fileName = Path.GetFileName(user.AvatarUrl);
                var filePath = Path.Combine(_webRootPath, "img", "avatars", fileName);
                // SỬA: Dùng IOFile thay vì File
                var exists = IOFile.Exists(filePath);

                return Ok(new
                {
                    hasAvatar = true,
                    fileExists = exists,
                    avatarUrl = user.AvatarUrl,
                    fileName = fileName,
                    fullPath = filePath,
                    webRoot = _webRootPath,
                    userEmail = userEmail,
                    accessibleUrl = $"https://localhost:7074{user.AvatarUrl}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpGet("list-avatar-files")]
        public IActionResult ListAvatarFiles()
        {
            try
            {
                var avatarsDir = Path.Combine(_webRootPath, "img", "avatars");
                if (!Directory.Exists(avatarsDir))
                {
                    return Ok(new
                    {
                        directoryExists = false,
                        message = "Avatars directory does not exist",
                        path = avatarsDir
                    });
                }

                // SỬA: Dùng IOFile.GetFiles thay vì File.GetFiles
                var files = Directory.GetFiles(avatarsDir)
                    .Select(file => new
                    {
                        fileName = Path.GetFileName(file),
                        fileSize = new FileInfo(file).Length,
                        // SỬA: Dùng IOFile.GetCreationTime và IOFile.GetLastWriteTime
                        created = IOFile.GetCreationTime(file),
                        modified = IOFile.GetLastWriteTime(file),
                        fullPath = file
                    })
                    .ToList();

                return Ok(new
                {
                    directoryExists = true,
                    fileCount = files.Count,
                    files = files,
                    directoryPath = avatarsDir
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("fix-missing-avatar")]
        public async Task<IActionResult> FixMissingAvatar()
        {
            try
            {
                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user == null) return Unauthorized();

                if (string.IsNullOrEmpty(user.AvatarUrl))
                {
                    return Ok(new
                    {
                        message = "User has no avatar to fix",
                        action = "none"
                    });
                }

                var fileName = Path.GetFileName(user.AvatarUrl);
                var filePath = Path.Combine(_webRootPath, "img", "avatars", fileName);
                // SỬA: Dùng IOFile thay vì File
                var exists = IOFile.Exists(filePath);

                if (!exists)
                {
                    // File missing in storage but exists in database
                    _logger.LogWarning($"🔧 Fixing missing avatar file: {fileName} for user: {userEmail}");

                    // Option 1: Set avatar to null
                    user.AvatarUrl = null;
                    var result = await _userManager.UpdateAsync(user);

                    if (result.Succeeded)
                    {
                        return Ok(new
                        {
                            message = "✅ Đã xóa avatar không tồn tại khỏi database",
                            action = "removed",
                            fileName = fileName,
                            previousAvatarUrl = user.AvatarUrl
                        });
                    }
                    else
                    {
                        return BadRequest(new
                        {
                            message = "❌ Không thể xóa avatar không tồn tại",
                            errors = result.Errors.Select(e => e.Description)
                        });
                    }
                }
                else
                {
                    return Ok(new
                    {
                        message = "✅ Avatar file exists, no fix needed",
                        action = "none",
                        fileExists = true
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in FixMissingAvatar");
                return StatusCode(500, new
                {
                    message = "❌ Lỗi khi xử lý avatar",
                    error = ex.Message
                });
            }
        }

        public class UpdateProfileDto
        {
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
            public DateTime? NgaySinh { get; set; }
            public string NgaySinhString { get; set; }
            public string GioiTinh { get; set; }
            public string DiaChi { get; set; }
        }
    }
}