using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using WireframeApi.Models;
using WireframeApi.Repositories;
using WireframeApi.Requests;
using WireframeApi.Responses;
using Microsoft.Extensions.Logging;

namespace WireframeApi.Controllers
{
    [Route("api/[controller]")]
    //[Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repo;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserRepository repo, ILogger<UserController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            _logger.LogInformation("Fetching all users.");
            var users = await _repo.GetAllAsync();
            _logger.LogInformation("Fetched {Count} users.", users?.Count() ?? 0);
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            _logger.LogInformation("Fetching user with ID: {UserId}", id);
            var user = await _repo.GetByIdAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found.", id);
                return NotFound($"User with ID {id} not found.");
            }

            _logger.LogInformation("User with ID {UserId} found.", id);
            return Ok(user);
        }

        /*
         * 
            {
              "fullName": "Krunal Kishor Kapadia",
              "icNumber": "880214566827",
              "phoneNumber": "8141679617",
              "email": "Krunal@gmail.com"
             }
         */
        [HttpPost("create-account")]
        public async Task<ActionResult<User>> CreateAccount([FromBody] CreateAccountRequest request)
        {
            _logger.LogInformation("Received create account request for IC: {ICNumber}", request.ICNumber);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for create account request.");
                return BadRequest(ModelState);
            }

            var existingByIC = await _repo.GetByICNumberAsync(request.ICNumber);
            if (existingByIC != null)
            {
                _logger.LogWarning("Account with IC {ICNumber} already exists.", request.ICNumber);
                return Conflict("An account with this IC number already exists. Please login to continue.");
            }

            var user = new User
            {
                FullName = request.FullName,
                ICNumber = request.ICNumber,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                Role = UserRole.User,
                IsOtpVerified = false,
                IsEmailVerified = false,
                HasAgreedToPrivacyPolicy = false
            };

            await _repo.AddAsync(user);
            await _repo.SaveAsync();

            _logger.LogInformation("Created new user with ID: {UserId}", user.Id);

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }



        [HttpPost("login-by-ic")]
        public async Task<IActionResult> LoginByIC([FromBody] string icNumber)
        {
            _logger.LogInformation("Login by IC requested for IC number: {ICNumber}", icNumber);

            var user = await _repo.GetByICNumberAsync(icNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for login by IC. IC number: {ICNumber}", icNumber);
                return NotFound("User not found.");
            }

            if (user.Role != UserRole.MigratedUser)
            {
                _logger.LogInformation("Migrating user with ID: {UserId} and IC number: {ICNumber}", user.Id, icNumber);
                user.Role = UserRole.MigratedUser;
                user.MigratedAt = DateTime.UtcNow;
                await _repo.SaveAsync();
                _logger.LogInformation("User migrated at {MigratedAt}", user.MigratedAt);
            }

            var maskedPhone = MaskPhone(user.PhoneNumber);
            _logger.LogInformation("Login by IC successful for user ID: {UserId}. Masked phone: {MaskedPhone}", user.Id, maskedPhone);

            return Ok(new { userId = user.Id, phone = maskedPhone });
        }

        private string MaskPhone(string phone)
        {
            if (phone.Length < 4) return "****";
            return $"***{phone.Substring(phone.Length - 4)}";
        }



        [HttpPost("generate-otp")]
        public async Task<IActionResult> GenerateOtp([FromBody] string phoneNumber)
        {
            _logger.LogInformation("OTP generation requested for phone: {PhoneNumber}", phoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(phoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for OTP generation. Phone: {PhoneNumber}", phoneNumber);
                return NotFound("User not found.");
            }

            var otp = new Random().Next(1000, 9999).ToString();
            user.Otp = otp;
            user.OtpGeneratedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(user);

            _logger.LogInformation("OTP {Otp} generated for user ID: {UserId} at {Time}", otp, user.Id, user.OtpGeneratedAt);

            return Ok($"OTP sent to {phoneNumber}");
        }


        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpRequest request)
        {
            _logger.LogInformation("OTP verification requested for phone: {PhoneNumber}", request.PhoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(request.PhoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for OTP verification. Phone: {PhoneNumber}", request.PhoneNumber);
                return NotFound("User not found.");
            }

            if (user.Otp != request.Otp)
            {
                _logger.LogWarning("Incorrect OTP entered for user ID: {UserId}. Provided: {ProvidedOtp}, Expected: {ExpectedOtp}", user.Id, request.Otp, user.Otp);
                return BadRequest("Incorrect OTP.");
            }

            if (user.OtpGeneratedAt < DateTime.UtcNow.AddMinutes(-5))
            {
                _logger.LogWarning("OTP expired for user ID: {UserId}. Generated at: {GeneratedAt}", user.Id, user.OtpGeneratedAt);
                return BadRequest("OTP expired.");
            }

            // Clear OTP after successful verification
            user.Otp = null;
            user.OtpGeneratedAt = null;
            user.IsOtpVerified = true;
            await _repo.UpdateAsync(user);

            _logger.LogInformation("OTP verified successfully for user ID: {UserId}", user.Id);

            return Ok("OTP verified successfully.");
        }


        [HttpPost("generate-email-otp")]
        public async Task<IActionResult> GenerateEmailOtp([FromBody] string email)
        {
            _logger.LogInformation("Email OTP generation requested for email: {Email}", email);

            var user = await _repo.GetByEmailAsync(email);
            if (user == null)
            {
                _logger.LogWarning("User not found for email OTP generation. Email: {Email}", email);
                return NotFound("User not found.");
            }

            if (user.EmailOtpGeneratedAt != null && user.EmailOtpGeneratedAt > DateTime.UtcNow.AddMinutes(-1))
            {
                _logger.LogWarning("Email OTP request too soon for user ID: {UserId}. Last generated at: {GeneratedAt}", user.Id, user.EmailOtpGeneratedAt);
                return BadRequest("Please wait before requesting a new OTP.");
            }

            var otp = new Random().Next(1000, 9999).ToString();
            user.EmailOtp = otp;
            user.EmailOtpGeneratedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(user);

            _logger.LogInformation("Email OTP {Otp} generated for user ID: {UserId} at {Time}", otp, user.Id, user.EmailOtpGeneratedAt);

            return Ok($"OTP sent to {email}");
        }

        [HttpPost("verify-email-otp")]
        public async Task<IActionResult> VerifyEmailOtp([FromBody] EmailOtpRequest request)
        {
            _logger.LogInformation("Email OTP verification requested for email: {Email}", request.Email);

            var user = await _repo.GetByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("User not found for email OTP verification. Email: {Email}", request.Email);
                return NotFound("User not found.");
            }

            if (user.EmailOtp != request.Otp)
            {
                _logger.LogWarning("Incorrect email OTP entered for user ID: {UserId}. Provided: {ProvidedOtp}, Expected: {ExpectedOtp}", user.Id, request.Otp, user.EmailOtp);
                return BadRequest("Incorrect OTP.");
            }

            if (user.EmailOtpGeneratedAt < DateTime.UtcNow.AddMinutes(-5))
            {
                _logger.LogWarning("Email OTP expired for user ID: {UserId}. Generated at: {GeneratedAt}", user.Id, user.EmailOtpGeneratedAt);
                return BadRequest("OTP expired.");
            }

            user.EmailOtp = null;
            user.EmailOtpGeneratedAt = null;
            user.IsEmailVerified = true;

            await _repo.UpdateAsync(user);

            _logger.LogInformation("Email OTP verified successfully for user ID: {UserId}", user.Id);

            return Ok("Email OTP verified successfully.");
        }

        [HttpPost("agree-privacy")]
        public async Task<IActionResult> AgreeToPrivacy([FromBody] string phoneNumber)
        {
            _logger.LogInformation("Privacy policy agreement requested for phone: {PhoneNumber}", phoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(phoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for privacy agreement. Phone: {PhoneNumber}", phoneNumber);
                return NotFound("User not found.");
            }

            user.HasAgreedToPrivacyPolicy = true;
            user.PrivacyPolicyAgreedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(user);

            _logger.LogInformation("Privacy policy agreement recorded for user ID: {UserId} at {Time}", user.Id, user.PrivacyPolicyAgreedAt);

            return Ok("Privacy policy agreement recorded.");
        }


        [HttpPost("set-pin")]
        public async Task<IActionResult> SetPin([FromBody] PinRequest request)
        {
            _logger.LogInformation("Set PIN request for phone: {PhoneNumber}", request.PhoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(request.PhoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for phone: {PhoneNumber}", request.PhoneNumber);
                return NotFound("User not found.");
            }

            if (request.Pin.Length != 6)
            {
                _logger.LogWarning("Invalid PIN length for phone: {PhoneNumber}", request.PhoneNumber);
                return BadRequest("PIN must be exactly 6 digits.");
            }

            user.Pin = request.Pin;
            await _repo.UpdateAsync(user);

            _logger.LogInformation("PIN set for user ID: {UserId}", user.Id);

            return Ok("PIN set successfully.");
        }


        [HttpPost("confirm-pin")]
        public async Task<IActionResult> ConfirmPin([FromBody] PinRequest request)
        {
            _logger.LogInformation("PIN confirmation requested for phone: {PhoneNumber}", request.PhoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(request.PhoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for PIN confirmation. Phone: {PhoneNumber}", request.PhoneNumber);
                return NotFound("User not found.");
            }

            if (user.Pin != request.Pin)
            {
                _logger.LogWarning("Incorrect PIN entered for user ID: {UserId}. Provided: {ProvidedPin}, Expected: {ExpectedPin}", user.Id, request.Pin, user.Pin);
                return BadRequest("Incorrect PIN.");
            }

            // Final migration check — only for users who came from migration flow
            if (user.Role == UserRole.User &&
                user.MigratedAt != null && // Only migrate if they came through migration flow
                user.IsOtpVerified &&
                user.IsEmailVerified &&
                user.HasAgreedToPrivacyPolicy)
            {
                _logger.LogInformation("Migrating user with ID: {UserId} after PIN confirmation.", user.Id);
                user.Role = UserRole.MigratedUser;
                await _repo.UpdateAsync(user);
            }


            _logger.LogInformation("PIN confirmed successfully for user ID: {UserId}", user.Id);
            return Ok("PIN confirmed successfully.");
        }

        [HttpPost("enable-biometric")]
        public async Task<IActionResult> EnableBiometric([FromBody] string phoneNumber)
        {
            _logger.LogInformation("Biometric enable requested for phone: {PhoneNumber}", phoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(phoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for biometric enable. Phone: {PhoneNumber}", phoneNumber);
                return NotFound("User not found.");
            }

            user.IsBiometricEnabled = true;
            await _repo.UpdateAsync(user);

            _logger.LogInformation("Biometric login enabled for user ID: {UserId}", user.Id);

            return Ok("Biometric login enabled.");
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetUserStatus([FromQuery] string phoneNumber)
        {
            _logger.LogInformation("User status requested for phone: {PhoneNumber}", phoneNumber);

            var user = await _repo.GetByPhoneNumberAsync(phoneNumber);
            if (user == null)
            {
                _logger.LogWarning("User not found for status request. Phone: {PhoneNumber}", phoneNumber);
                return NotFound("User not found.");
            }

            var status = new UserStatusResponse
            {
                IsOtpVerified = user.IsOtpVerified,
                IsEmailVerified = user.IsEmailVerified,
                HasAgreedToPrivacyPolicy = user.HasAgreedToPrivacyPolicy,
                Role = user.Role.ToString(),
                IsBiometricEnabled = user.IsBiometricEnabled
            };

            _logger.LogInformation("User status returned for user ID: {UserId}", user.Id);

            return Ok(status);
        }


        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, [FromBody] User user)
        //{
        //    _logger.LogInformation("Update requested for user ID: {UserId}", id);

        //    if (!ModelState.IsValid)
        //    {
        //        _logger.LogWarning("Invalid model state for update request. User ID: {UserId}", id);
        //        return BadRequest(ModelState);
        //    }

        //    var existingUser = await _repo.GetByIdAsync(id);
        //    if (existingUser == null)
        //    {
        //        _logger.LogWarning("User with ID {UserId} not found for update.", id);
        //        return NotFound($"User with ID {id} not found.");
        //    }

        //    // Update basic fields
        //    existingUser.FullName = user.FullName;
        //    existingUser.ICNumber = user.ICNumber;
        //    existingUser.PhoneNumber = user.PhoneNumber;
        //    existingUser.Email = user.Email;
        //    existingUser.Pin = user.Pin;

        //    // Update role and migration timestamp only if transitioning to MigratedUser
        //    if (existingUser.Role != UserRole.MigratedUser && user.Role == UserRole.MigratedUser)
        //    {
        //        _logger.LogInformation("Migrating user with ID: {UserId} during update.", id);
        //        existingUser.Role = UserRole.MigratedUser;
        //        existingUser.MigratedAt = DateTime.UtcNow;
        //    }
        //    else if (existingUser.Role != user.Role && existingUser.Role != UserRole.MigratedUser)
        //    {
        //        _logger.LogInformation("Role updated for user ID: {UserId} from {OldRole} to {NewRole}", id, existingUser.Role, user.Role);
        //        existingUser.Role = user.Role; // Update role only if not already migrated
        //    }

        //    // Include privacy agreement fields
        //    if (user.HasAgreedToPrivacyPolicy && !existingUser.HasAgreedToPrivacyPolicy)
        //    {
        //        _logger.LogInformation("Privacy policy agreement updated for user ID: {UserId}", id);
        //        existingUser.HasAgreedToPrivacyPolicy = true;
        //        existingUser.PrivacyPolicyAgreedAt = user.PrivacyPolicyAgreedAt ?? DateTime.UtcNow;
        //    }

        //    await _repo.UpdateAsync(existingUser);
        //    _logger.LogInformation("User with ID {UserId} updated successfully.", id);
        //    return NoContent();
        //}


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Delete requested for user ID: {UserId}", id);

            var user = await _repo.GetByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found for delete.", id);
                return NotFound($"User with ID {id} not found.");
            }

            await _repo.DeleteAsync(id);
            _logger.LogInformation("User with ID {UserId} deleted successfully.", id);
            return NoContent();
        }

    }
}