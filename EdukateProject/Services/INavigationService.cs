using System.Collections.Generic;
using System.Threading.Tasks;

namespace Edukate;

public interface INavigationService
{
    Task<List<NavigationItemViewModel>> GetNavigationItems();
}