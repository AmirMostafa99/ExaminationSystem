using AutoMapper;
using ExaminationSystem.DTOs.InstructorDTOs;
using ExaminationSystem.Models.Enums;
using ExaminationSystem.Services.Abstract;
using ExaminationSystem.ViewModels;
using ExaminationSystem.ViewModels.Instructor;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly IInstructorService _instructorService;
        private readonly IMapper _mapper;

        public InstructorController(IInstructorService instructorService, IMapper mapper)
        {
            _instructorService = instructorService;
            _mapper = mapper;
        }

        // GET: Instructor/GetAll
        [HttpGet]
        public async Task<ResponseViewModel<IEnumerable<InstructorReadVm>>> GetAll()
        {
            var dtos = await _instructorService.GetAllAsync();
            var vms = _mapper.Map<IEnumerable<InstructorReadVm>>(dtos);

            // نفس الفكرة: خلت عدم وجود بيانات = 200 مع IsSuccess=false
            if (!vms.Any())
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return ResponseViewModel<IEnumerable<InstructorReadVm>>
                    .Fail("No instructors found.", ErrorCode.InstructorNotFound, vms);
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<IEnumerable<InstructorReadVm>>
                .Success(vms, "Instructors retrieved successfully.");
        }

        // GET: Instructor/GetById/5
        [HttpGet("{id:int}")]
        public async Task<ResponseViewModel<InstructorReadVm>> GetById(int id)
        {
            var dto = await _instructorService.GetByIdAsync(id);

            if (dto is null)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return ResponseViewModel<InstructorReadVm>
                    .Fail("Instructor not found.", ErrorCode.InstructorNotFound);
            }

            var vm = _mapper.Map<InstructorReadVm>(dto);

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<InstructorReadVm>
                .Success(vm, "Instructor retrieved successfully.");
        }

        // POST: Instructor/Add
        [HttpPost]
        public async Task<ResponseViewModel<int>> Add([FromBody] InstructorCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ResponseViewModel<int>
                    .Fail("Validation error.", ErrorCode.InvalidCouseID);
            }

            var dto = _mapper.Map<InstructorCreateDto>(vm);
            var newId = await _instructorService.CreateAsync(dto);

            Response.StatusCode = StatusCodes.Status201Created;
            return ResponseViewModel<int>
                .Success(newId, "Instructor created successfully.");
        }

        // PUT: Instructor/Update/5
        [HttpPut("{id:int}")]
        public async Task<ResponseViewModel<object>> Update(int id, [FromBody] InstructorUpdateVm vm)
        {
            if (id != vm.Id)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ResponseViewModel<object>
                    .Fail("Id mismatch.", ErrorCode.InvalidCouseID);
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ResponseViewModel<object>
                    .Fail("Validation error.", ErrorCode.InvalidCouseID);
            }

            var dto = _mapper.Map<InstructorUpdateDto>(vm);
            var success = await _instructorService.UpdateAsync(dto);

            if (!success)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return ResponseViewModel<object>
                    .Fail("Instructor not found.", ErrorCode.InstructorNotFound);
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<object>
                .Success(null!, "Instructor updated successfully.");
        }

        // DELETE: Instructor/Delete/5
        [HttpDelete("{id:int}")]
        public async Task<ResponseViewModel<object>> Delete(int id)
        {
            var success = await _instructorService.DeleteAsync(id);

            if (!success)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return ResponseViewModel<object>
                    .Fail("Instructor not found.", ErrorCode.InstructorNotFound);
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<object>
                .Success(null!, "Instructor deleted successfully.");
        }
    }
}
