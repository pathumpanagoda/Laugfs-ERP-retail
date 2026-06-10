using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;
using System.Linq;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class UserService : IUserService
    {
        private readonly IUsersRepository _userRepository;
        private readonly ILoginRepository _loginRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IPasswordPolicyRepository _passwordPolicyRepository;

        public UserService(IUsersRepository repository, ILoginRepository loginRepository, IMapper mapper, IPasswordHasher<User> passwordHasher
                           , IPasswordPolicyRepository passwordPolicyRepository)
        {
            _userRepository = repository;
            _loginRepository = loginRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _passwordPolicyRepository = passwordPolicyRepository;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            IEnumerable<Model.User> items = await _userRepository.GetAllAsync();
            IEnumerable<User> dataItems = _mapper.Map<IEnumerable<User>>(items);

            return dataItems;
        }

        public async Task<Response<User>> FindByIdAsync(int userId)
        {
            Model.User item = await _userRepository.FindByIdAsync(userId);
            Login login = _mapper.Map<Login>(item.Login);

            User dataItem = _mapper.Map<User>(item);
            dataItem.Login = login;

            return new Response<User>() { Data = dataItem, Status = 0 };
        }

        public async Task<Response<IEnumerable<User>>> GetAllByDesignationAsync(int designationId, int userId, int companyId)
        {
            IEnumerable<Model.User> items = await _userRepository.GetAllByDesignationAsync(designationId, userId, companyId);
            IEnumerable<User> dataItems = _mapper.Map<IEnumerable<User>>(items);

            return new Response<IEnumerable<User>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetParentUsersShortListAsync(int designationId)
        {
            IEnumerable<Model.User> items = await _userRepository.GetParentUsersOfDesignationAsync(designationId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            var items = await _userRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<User> SaveAsync(User user)
        {
            bool isCodeExists = user.UserId == default && await _userRepository.FindByCodeAsync(user.UserCode) != null;
            bool isUserNameExists = user.UserId == default && await _loginRepository.FindAsync(user.Login.Username) != null;

            if (isCodeExists)
                throw new Exception("User ID already exists.");
            if (isUserNameExists)
                throw new Exception("Username already exists.");

            Model.PasswordPolicy passwordPolicy = await _passwordPolicyRepository.GetByCompanyIdAsync(user.DefaultCompanyId);

            if (passwordPolicy != null)
            {
                if (!HasMinimumLength(user.PasswordHash, passwordPolicy.RequiredLength.Value))
                    throw new Exception($"Minimum password length should be ${passwordPolicy.RequiredLength}");

                if (passwordPolicy.RequireDigit.Value && !HasDigit(user.PasswordHash))
                    throw new Exception("Password should contain at least one digit.");

                if (passwordPolicy.RequireLowercase.Value && !HasLowerCaseLetter(user.PasswordHash))
                    throw new Exception("Password should contain at least one lower case letter.");

                if (passwordPolicy.RequireUppercase.Value && !HasUpperCaseLetter(user.PasswordHash))
                    throw new Exception("Password should contain at least one upper case character.");

                if (passwordPolicy.RequireNonLetterOrDigit.Value && !HasSpecialChar(user.PasswordHash))
                    throw new Exception("Password should contain at least one special character.");
            }

            user.Login.LoginId = user.UserId;
            if(!String.IsNullOrEmpty(user.Login.PasswordHash))
                user.Login.PasswordHash = _passwordHasher.HashPassword(user, user.Login.PasswordHash);
            user.Login.ModifiedUserId = user.ModifiedUserId;

            var modelUser = _mapper.Map<Model.User>(user);
            var modelLogin = _mapper.Map<Model.Login>(user.Login);
            if(user.UserId == default)
                modelLogin.CreationDate = DateTime.Now;

            modelUser.Login = modelLogin;

            modelUser = await _userRepository.SaveAsync(modelUser);
            user = _mapper.Map<User>(modelUser);
            user.Login = _mapper.Map<Login>(modelUser.Login);

            return user;
        }

        public async Task ToggleActivationAsync(int id)
        {
            await _userRepository.ToggleActivationAsync(id);
        }


        private bool HasMinimumLength(string password, int minLength)
        {
            return password.Length >= minLength;
        }

        private bool HasMinimumUniqueChars(string password, int minUniqueChars)
        {
            return password.Distinct().Count() >= minUniqueChars;
        }

        private bool HasDigit(string password)
        {
            return password.Any(c => char.IsDigit(c));
        }

        private bool HasSpecialChar(string password)
        {
            return password.IndexOfAny("!@#$%^&*?_~-£().,".ToCharArray()) != -1;
        }

        private bool HasUpperCaseLetter(string password)
        {
            return password.Any(c => char.IsUpper(c));
        }

        private bool HasLowerCaseLetter(string password)
        {
            return password.Any(c => char.IsLower(c));
        }
    }
}
