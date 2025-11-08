using KioskServer.DTO;

namespace KioskServer.Service
{
    /// <summary>
    /// 메뉴 데이터에 접근하기 위한 인터페이스
    /// </summary>
    public interface IMenuService
    {
        //모든 카테고리 목록을 가지고 온다.(DB를 위해 비동기 Task 정의)
        Task<List<MenuCategoryDTO>?> GetCategoriesASync();


        //모든 상품 목록을 가지고 온다.(DB를 위해 비동기 Task 정의)
        Task<List<MenuProductDTO>> GetProductsByCategoryIdASync(string categoryId);

        //관리자 모드용
        // Task AddProductAsync(MenuProduct product);
        // Task UpdateProductAsync(MenuProduct product);
        // Task DeleteProductAsync(string productId);
    }
}
