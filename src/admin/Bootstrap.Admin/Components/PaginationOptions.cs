using System;

namespace Bootstrap.Admin.Components
{
    /// <summary>
    /// 页码组件选项类
    /// </summary>
    public class PaginationOptions
    {
        private bool _modify;

        private int _totalCount;
        /// <summary>
        /// 获得/设置 数据总数
        /// </summary>
        public int TotalCount
        {
            get { return _totalCount; }
            set
            {
                _totalCount = value;
                _modify = true;
            }
        }

        /// <summary>
        /// 获得/设置 当前页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        private int _pageItems = 20;
        /// <summary>
        /// 获得/设置 每页数据条目数量 默认 20 行
        /// </summary>
        public int PageItems
        {
            get { return _pageItems; }
            set
            {
                _pageItems = value;
                _modify = true;
            }
        }

        private int _pcount = 1;
        /// <summary>
        /// 获得/设置 页码总数
        /// </summary>
        public int PageCount
        {
            get
            {
                if (_modify && PageItems > 0)
                {
                    _pcount = (int)Math.Ceiling(TotalCount * 1.0 / PageItems);
                    _modify = false;
                }
                return _pcount;
            }
        }
    }
}
