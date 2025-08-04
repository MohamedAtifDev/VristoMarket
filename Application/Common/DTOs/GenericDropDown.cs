using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Application.Common.DTOs
{
    public  class GenericDropDown 
    {
        public int  Id { get; set; }

        public string ArName { get; set; } = null!;

        public string EnName { get; set; } = null!;
    }
}
