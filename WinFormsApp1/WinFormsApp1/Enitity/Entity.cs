﻿﻿﻿﻿﻿﻿﻿﻿﻿using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qqDest.Enitity
{
    public class User
    {
        //用户ID 唯一性
        public int Id { get; set; }
        private static int nextId = 1;
        public User()
        {
            this.Id = nextId++;
        }

        /// <summary>
        /// 账号
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string PassWord { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string NickName {  get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string  Phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        // 重写ToString，方便序列化输出
        public override string ToString()
        {
            // 密码脱敏（重要！避免明文记录）
            var safeUser = new
            {
                Id = this.Id,
                UserName = this.UserName,
                PassWord = "******", // 脱敏处理
                NickName = this.NickName,
                Phone = this.Phone,
                Email = this.Email
            };
            return JsonConvert.SerializeObject(safeUser, Formatting.Indented);
        }
    }
}
