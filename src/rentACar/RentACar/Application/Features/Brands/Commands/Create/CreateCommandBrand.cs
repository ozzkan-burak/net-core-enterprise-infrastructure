using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Brands.Commands.Create;

internal class CreateCommandBrand:IRequest<CreatedBrandResponse>
{
    public string Name { get; set; } = null!;

    public class CreateCommandBrandHandler : IRequestHandler<CreateCommandBrand, CreatedBrandResponse>
    {
        public Task<CreatedBrandResponse> Handle(CreateCommandBrand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
