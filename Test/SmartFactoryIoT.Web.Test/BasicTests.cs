using SmartFactoryIoT.Application.Utils;
using SmartFactoryIoT.EntityFramework.Core;
using Xunit;

namespace SmartFactoryIoT.Web.Test
{
    /// <summary>
    /// 基础工具单元测试（示例）。
    /// </summary>
    public class BasicTests
    {
        [Fact]
        public void Md5_Should_Match_Known_Value()
        {
            // 123456 的 32 位小写 MD5
            Assert.Equal("e10adc3949ba59abbe56e057f20f883e", MD5Helper.Hash("123456"));
        }

        [Theory]
        [InlineData("CreatedTime", "created_time")]
        [InlineData("DoorWayCode", "door_way_code")]
        [InlineData("Id", "id")]
        [InlineData("MacAddress", "mac_address")]
        public void SnakeCase_Should_Convert(string input, string expected)
        {
            Assert.Equal(expected, SnakeCaseExtensions.ToSnakeCase(input));
        }
    }
}
