using BL.Dtos;
using BL.Services;
using DAL.Models;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contract
{
    public interface IShipmentCommand : IBaseService<TbShipment,ShipmentDto>
    {
        public Task Create(ShipmentDto dto);
        public Task Edit(ShipmentDto dto);
        public Task EditFields(Guid id, Action<TbShipment> updateAction);
    }
}
