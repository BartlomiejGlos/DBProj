using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBModel.Migrations
{
    /// <inheritdoc />
    public partial class FixQuestionMark : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Currency",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PluralName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sign = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currency", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiscountTargets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TargetPropertyName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscountTargets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GlobalizationLanguages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GlobalizationString = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalizationLanguages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GPCClassification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GPCID = table.Column<long>(type: "bigint", nullable: false),
                    GPCName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPCClassification", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GUID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MediaSetURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemSpecificDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitStock = table.Column<int>(type: "int", nullable: false),
                    ItemsPerUnit = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutsideAttribute",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutsideAttribute", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserPhoneNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ISBuisness = table.Column<bool>(type: "bit", nullable: false),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_CountryId = table.Column<int>(type: "int", nullable: false),
                    VATValue = table.Column<double>(type: "float", nullable: false),
                    Juristdiction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VATType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vats_Countries_FK_CountryId",
                        column: x => x.FK_CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SellerDiscounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiscountCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FK_ApplicableItemHeaders = table.Column<int>(type: "int", nullable: false),
                    DiscountAmount = table.Column<double>(type: "float", nullable: false),
                    IsPercantageDiscount = table.Column<bool>(type: "bit", nullable: false),
                    DicountTargetId = table.Column<int>(type: "int", nullable: false),
                    ApplicableTimeStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApplicableTimeEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Applicable = table.Column<int>(type: "int", nullable: false),
                    DiscountTargetId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerDiscounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerDiscounts_DiscountTargets_DiscountTargetId",
                        column: x => x.DiscountTargetId,
                        principalTable: "DiscountTargets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GPCClassificationsGlobalizationLanguages",
                columns: table => new
                {
                    GPCClassificationLanguagesId = table.Column<int>(type: "int", nullable: false),
                    GlobalizationLanguagesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPCClassificationsGlobalizationLanguages", x => new { x.GPCClassificationLanguagesId, x.GlobalizationLanguagesId });
                    table.ForeignKey(
                        name: "FK_GPCClassificationsGlobalizationLanguages_GPCClassification_GPCClassificationLanguagesId",
                        column: x => x.GPCClassificationLanguagesId,
                        principalTable: "GPCClassification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GPCClassificationsGlobalizationLanguages_GlobalizationLanguages_GlobalizationLanguagesId",
                        column: x => x.GlobalizationLanguagesId,
                        principalTable: "GlobalizationLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GPCJunction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_ChildId = table.Column<int>(type: "int", nullable: true),
                    FK_ParentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPCJunction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GPCJunction_GPCClassification_FK_ChildId",
                        column: x => x.FK_ChildId,
                        principalTable: "GPCClassification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GPCJunction_GPCClassification_FK_ParentId",
                        column: x => x.FK_ParentId,
                        principalTable: "GPCClassification",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CurrencyItem",
                columns: table => new
                {
                    CurrenciesId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrencyItem", x => new { x.CurrenciesId, x.ItemId });
                    table.ForeignKey(
                        name: "FK_CurrencyItem_Currency_CurrenciesId",
                        column: x => x.CurrenciesId,
                        principalTable: "Currency",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CurrencyItem_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GlobalizationLanguagesItem",
                columns: table => new
                {
                    GlobalizationLanguagesId = table.Column<int>(type: "int", nullable: false),
                    ItemsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalizationLanguagesItem", x => new { x.GlobalizationLanguagesId, x.ItemsId });
                    table.ForeignKey(
                        name: "FK_GlobalizationLanguagesItem_GlobalizationLanguages_GlobalizationLanguagesId",
                        column: x => x.GlobalizationLanguagesId,
                        principalTable: "GlobalizationLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GlobalizationLanguagesItem_Items_ItemsId",
                        column: x => x.ItemsId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GPCAttributesJunction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_GPCId = table.Column<int>(type: "int", nullable: true),
                    FK_OutsideAttributeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPCAttributesJunction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GPCAttributesJunction_GPCClassification_FK_GPCId",
                        column: x => x.FK_GPCId,
                        principalTable: "GPCClassification",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GPCAttributesJunction_OutsideAttribute_FK_OutsideAttributeId",
                        column: x => x.FK_OutsideAttributeId,
                        principalTable: "OutsideAttribute",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Admins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sellers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fk_UserId = table.Column<int>(type: "int", nullable: false),
                    SellerScore = table.Column<string>(type: "nvarchar(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sellers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sellers_Users_Fk_UserId",
                        column: x => x.Fk_UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AttributeItemJuctions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_ClassAttributeJunction = table.Column<int>(type: "int", nullable: false),
                    FK_Item = table.Column<int>(type: "int", nullable: false),
                    GPCClassificationsId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeItemJuctions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttributeItemJuctions_GPCAttributesJunction_FK_ClassAttributeJunction",
                        column: x => x.FK_ClassAttributeJunction,
                        principalTable: "GPCAttributesJunction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttributeItemJuctions_GPCClassification_GPCClassificationsId",
                        column: x => x.GPCClassificationsId,
                        principalTable: "GPCClassification",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttributeItemJuctions_Items_FK_Item",
                        column: x => x.FK_Item,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GPCClassificationAttributeJunctionGlobalizationLanguages",
                columns: table => new
                {
                    AttributeLanguagesId = table.Column<int>(type: "int", nullable: false),
                    GlobalizationLanguagesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPCClassificationAttributeJunctionGlobalizationLanguages", x => new { x.AttributeLanguagesId, x.GlobalizationLanguagesId });
                    table.ForeignKey(
                        name: "FK_GPCClassificationAttributeJunctionGlobalizationLanguages_GPCAttributesJunction_AttributeLanguagesId",
                        column: x => x.AttributeLanguagesId,
                        principalTable: "GPCAttributesJunction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GPCClassificationAttributeJunctionGlobalizationLanguages_GlobalizationLanguages_GlobalizationLanguagesId",
                        column: x => x.GlobalizationLanguagesId,
                        principalTable: "GlobalizationLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_ItemId = table.Column<int>(type: "int", nullable: false),
                    VATLessSaleAvailable = table.Column<bool>(type: "bit", nullable: false),
                    PostTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThumbnailURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipmentAvailable = table.Column<bool>(type: "bit", nullable: false),
                    ItemAdress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitPrice = table.Column<double>(type: "float", nullable: false),
                    ListedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeListDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FK_VatId = table.Column<int>(type: "int", nullable: false),
                    SellersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemHeaders_Items_FK_ItemId",
                        column: x => x.FK_ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemHeaders_Sellers_SellersId",
                        column: x => x.SellersId,
                        principalTable: "Sellers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SellerSellerDiscounts",
                columns: table => new
                {
                    DiscountsId = table.Column<int>(type: "int", nullable: false),
                    SellersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerSellerDiscounts", x => new { x.DiscountsId, x.SellersId });
                    table.ForeignKey(
                        name: "FK_SellerSellerDiscounts_SellerDiscounts_DiscountsId",
                        column: x => x.DiscountsId,
                        principalTable: "SellerDiscounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SellerSellerDiscounts_Sellers_SellersId",
                        column: x => x.SellersId,
                        principalTable: "Sellers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_UserId = table.Column<int>(type: "int", nullable: false),
                    FK_SellerId = table.Column<int>(type: "int", nullable: false),
                    FK_OrderDetailsId = table.Column<int>(type: "int", nullable: false),
                    TransactionTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionScore = table.Column<byte>(type: "tinyint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Sellers_FK_SellerId",
                        column: x => x.FK_SellerId,
                        principalTable: "Sellers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transactions_Users_FK_UserId",
                        column: x => x.FK_UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ApplicableDiscountsItemHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_SellerDiscountsId = table.Column<int>(type: "int", nullable: false),
                    FK_ItemHeaderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicableDiscountsItemHeaders", x => new { x.Id, x.FK_SellerDiscountsId, x.FK_ItemHeaderId });
                    table.ForeignKey(
                        name: "FK_ApplicableDiscountsItemHeaders_ItemHeaders_FK_ItemHeaderId",
                        column: x => x.FK_ItemHeaderId,
                        principalTable: "ItemHeaders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ApplicableDiscountsItemHeaders_SellerDiscounts_FK_SellerDiscountsId",
                        column: x => x.FK_SellerDiscountsId,
                        principalTable: "SellerDiscounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemHeaderVAT",
                columns: table => new
                {
                    FK_VatId = table.Column<int>(type: "int", nullable: false),
                    RegisteredVATsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemHeaderVAT", x => new { x.FK_VatId, x.RegisteredVATsId });
                    table.ForeignKey(
                        name: "FK_ItemHeaderVAT_ItemHeaders_FK_VatId",
                        column: x => x.FK_VatId,
                        principalTable: "ItemHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemHeaderVAT_Vats_RegisteredVATsId",
                        column: x => x.RegisteredVATsId,
                        principalTable: "Vats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShippingCarriers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookingApiUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemHeaderId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingCarriers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShippingCarriers_ItemHeaders_ItemHeaderId",
                        column: x => x.ItemHeaderId,
                        principalTable: "ItemHeaders",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DeliveryTypesShippingCarriers",
                columns: table => new
                {
                    CarriersId = table.Column<int>(type: "int", nullable: false),
                    DeliveryTypesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryTypesShippingCarriers", x => new { x.CarriersId, x.DeliveryTypesId });
                    table.ForeignKey(
                        name: "FK_DeliveryTypesShippingCarriers_DeliveryTypes_DeliveryTypesId",
                        column: x => x.DeliveryTypesId,
                        principalTable: "DeliveryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeliveryTypesShippingCarriers_ShippingCarriers_CarriersId",
                        column: x => x.CarriersId,
                        principalTable: "ShippingCarriers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppliedDiscounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_SellerDiscountsId = table.Column<int>(type: "int", nullable: false),
                    FK_OrderDetailsId = table.Column<int>(type: "int", nullable: false),
                    FK_OrderDetails = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppliedDiscounts", x => new { x.Id, x.FK_SellerDiscountsId, x.FK_OrderDetailsId });
                    table.ForeignKey(
                        name: "FK_AppliedDiscounts_SellerDiscounts_FK_SellerDiscountsId",
                        column: x => x.FK_SellerDiscountsId,
                        principalTable: "SellerDiscounts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Deliveries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_DeliveryTypeId = table.Column<int>(type: "int", nullable: true),
                    FK_UserId = table.Column<int>(type: "int", nullable: true),
                    TrackingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedDelivery = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Delivered = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deliveries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Deliveries_Users_FK_UserId",
                        column: x => x.FK_UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemHeaderLocation",
                columns: table => new
                {
                    ItemHeadersId = table.Column<int>(type: "int", nullable: false),
                    LocationsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemHeaderLocation", x => new { x.ItemHeadersId, x.LocationsId });
                    table.ForeignKey(
                        name: "FK_ItemHeaderLocation_ItemHeaders_ItemHeadersId",
                        column: x => x.ItemHeadersId,
                        principalTable: "ItemHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemsOrderQuantities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_OrderDetailsId = table.Column<int>(type: "int", nullable: false),
                    FK_ItemHeaderId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsOrderQuantities", x => new { x.Id, x.FK_OrderDetailsId, x.FK_ItemHeaderId });
                    table.ForeignKey(
                        name: "FK_ItemsOrderQuantities_ItemHeaders_FK_ItemHeaderId",
                        column: x => x.FK_ItemHeaderId,
                        principalTable: "ItemHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_CountryId = table.Column<int>(type: "int", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Lattitude = table.Column<double>(type: "float", nullable: false),
                    Adress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    ShippingDetailsId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Locations_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LocationUser",
                columns: table => new
                {
                    LocationsId = table.Column<int>(type: "int", nullable: false),
                    UsersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationUser", x => new { x.LocationsId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_LocationUser_Locations_LocationsId",
                        column: x => x.LocationsId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LocationUser_Users_UsersId",
                        column: x => x.UsersId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShippingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FK_Delivery = table.Column<int>(type: "int", nullable: false),
                    DeliveryInstructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickupInstructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippingPrice = table.Column<double>(type: "float", nullable: false),
                    ShippingCarrierId = table.Column<int>(type: "int", nullable: false),
                    ShippingDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShippingDetails_Locations_FK_Delivery",
                        column: x => x.FK_Delivery,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShippingDetails_ShippingCarriers_ShippingCarrierId",
                        column: x => x.ShippingCarrierId,
                        principalTable: "ShippingCarriers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_UserId = table.Column<int>(type: "int", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PurchaseTotal = table.Column<double>(type: "float", nullable: false),
                    DeliveryTotal = table.Column<double>(type: "float", nullable: false),
                    AdditionalFees = table.Column<double>(type: "float", nullable: false),
                    DiscountsTotal = table.Column<double>(type: "float", nullable: false),
                    TransactionTotal = table.Column<double>(type: "float", nullable: false),
                    AdditionalFeesDescription = table.Column<string>(type: "nvarchar(1200)", maxLength: 1200, nullable: true),
                    OrderShippingDetailsId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id)
                        .Annotation("SqlServer:Clustered", true);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderDetails_ShippingDetails_OrderShippingDetailsId",
                        column: x => x.OrderShippingDetailsId,
                        principalTable: "ShippingDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Users_FK_UserId",
                        column: x => x.FK_UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetailsUserTransactions",
                columns: table => new
                {
                    FK_OrderDetailsId = table.Column<int>(type: "int", nullable: false),
                    OrderDetailsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetailsUserTransactions", x => new { x.FK_OrderDetailsId, x.OrderDetailsId });
                    table.ForeignKey(
                        name: "FK_OrderDetailsUserTransactions_OrderDetails_OrderDetailsId",
                        column: x => x.OrderDetailsId,
                        principalTable: "OrderDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetailsUserTransactions_Transactions_FK_OrderDetailsId",
                        column: x => x.FK_OrderDetailsId,
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admins_UserId",
                table: "Admins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicableDiscountsItemHeaders_FK_ItemHeaderId",
                table: "ApplicableDiscountsItemHeaders",
                column: "FK_ItemHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicableDiscountsItemHeaders_FK_SellerDiscountsId",
                table: "ApplicableDiscountsItemHeaders",
                column: "FK_SellerDiscountsId");

            migrationBuilder.CreateIndex(
                name: "IX_AppliedDiscounts_FK_OrderDetails",
                table: "AppliedDiscounts",
                column: "FK_OrderDetails");

            migrationBuilder.CreateIndex(
                name: "IX_AppliedDiscounts_FK_SellerDiscountsId",
                table: "AppliedDiscounts",
                column: "FK_SellerDiscountsId");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeItemJuctions_FK_ClassAttributeJunction",
                table: "AttributeItemJuctions",
                column: "FK_ClassAttributeJunction");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeItemJuctions_FK_Item",
                table: "AttributeItemJuctions",
                column: "FK_Item");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeItemJuctions_GPCClassificationsId",
                table: "AttributeItemJuctions",
                column: "GPCClassificationsId");

            migrationBuilder.CreateIndex(
                name: "IX_Currency_Name",
                table: "Currency",
                column: "Name",
                unique: true,
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyItem_ItemId",
                table: "CurrencyItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_FK_DeliveryTypeId",
                table: "Deliveries",
                column: "FK_DeliveryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_FK_UserId",
                table: "Deliveries",
                column: "FK_UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryTypesShippingCarriers_DeliveryTypesId",
                table: "DeliveryTypesShippingCarriers",
                column: "DeliveryTypesId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalizationLanguages_GlobalizationString",
                table: "GlobalizationLanguages",
                column: "GlobalizationString",
                unique: true,
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_GlobalizationLanguagesItem_ItemsId",
                table: "GlobalizationLanguagesItem",
                column: "ItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_GPCAttributesJunction_FK_GPCId",
                table: "GPCAttributesJunction",
                column: "FK_GPCId");

            migrationBuilder.CreateIndex(
                name: "IX_GPCAttributesJunction_FK_OutsideAttributeId",
                table: "GPCAttributesJunction",
                column: "FK_OutsideAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_GPCClassificationAttributeJunctionGlobalizationLanguages_GlobalizationLanguagesId",
                table: "GPCClassificationAttributeJunctionGlobalizationLanguages",
                column: "GlobalizationLanguagesId");

            migrationBuilder.CreateIndex(
                name: "IX_GPCClassificationsGlobalizationLanguages_GlobalizationLanguagesId",
                table: "GPCClassificationsGlobalizationLanguages",
                column: "GlobalizationLanguagesId");

            migrationBuilder.CreateIndex(
                name: "IX_GPCJunction_FK_ChildId",
                table: "GPCJunction",
                column: "FK_ChildId");

            migrationBuilder.CreateIndex(
                name: "IX_GPCJunction_FK_ParentId",
                table: "GPCJunction",
                column: "FK_ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemHeaderLocation_LocationsId",
                table: "ItemHeaderLocation",
                column: "LocationsId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemHeaders_FK_ItemId",
                table: "ItemHeaders",
                column: "FK_ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemHeaders_SellersId",
                table: "ItemHeaders",
                column: "SellersId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemHeaderVAT_RegisteredVATsId",
                table: "ItemHeaderVAT",
                column: "RegisteredVATsId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsOrderQuantities_FK_ItemHeaderId",
                table: "ItemsOrderQuantities",
                column: "FK_ItemHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsOrderQuantities_FK_OrderDetailsId",
                table: "ItemsOrderQuantities",
                column: "FK_OrderDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CountryId",
                table: "Locations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ShippingDetailsId",
                table: "Locations",
                column: "ShippingDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationUser_UsersId",
                table: "LocationUser",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_CountryId",
                table: "OrderDetails",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_FK_UserId",
                table: "OrderDetails",
                column: "FK_UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderShippingDetailsId",
                table: "OrderDetails",
                column: "OrderShippingDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetailsUserTransactions_OrderDetailsId",
                table: "OrderDetailsUserTransactions",
                column: "OrderDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerDiscounts_DiscountTargetId",
                table: "SellerDiscounts",
                column: "DiscountTargetId");

            migrationBuilder.CreateIndex(
                name: "IX_Sellers_Fk_UserId",
                table: "Sellers",
                column: "Fk_UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerSellerDiscounts_SellersId",
                table: "SellerSellerDiscounts",
                column: "SellersId");

            migrationBuilder.CreateIndex(
                name: "IX_ShippingCarriers_ItemHeaderId",
                table: "ShippingCarriers",
                column: "ItemHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_ShippingDetails_FK_Delivery",
                table: "ShippingDetails",
                column: "FK_Delivery");

            migrationBuilder.CreateIndex(
                name: "IX_ShippingDetails_ShippingCarrierId",
                table: "ShippingDetails",
                column: "ShippingCarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_FK_SellerId",
                table: "Transactions",
                column: "FK_SellerId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_FK_UserId",
                table: "Transactions",
                column: "FK_UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserPhoneNumber",
                table: "Users",
                column: "UserPhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vats_FK_CountryId",
                table: "Vats",
                column: "FK_CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppliedDiscounts_OrderDetails_FK_OrderDetails",
                table: "AppliedDiscounts",
                column: "FK_OrderDetails",
                principalTable: "OrderDetails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_ShippingDetails_FK_DeliveryTypeId",
                table: "Deliveries",
                column: "FK_DeliveryTypeId",
                principalTable: "ShippingDetails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemHeaderLocation_Locations_LocationsId",
                table: "ItemHeaderLocation",
                column: "LocationsId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemsOrderQuantities_OrderDetails_FK_OrderDetailsId",
                table: "ItemsOrderQuantities",
                column: "FK_OrderDetailsId",
                principalTable: "OrderDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_ShippingDetails_ShippingDetailsId",
                table: "Locations",
                column: "ShippingDetailsId",
                principalTable: "ShippingDetails",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sellers_Users_Fk_UserId",
                table: "Sellers");

            migrationBuilder.DropForeignKey(
                name: "FK_ShippingCarriers_ItemHeaders_ItemHeaderId",
                table: "ShippingCarriers");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_ShippingDetails_ShippingDetailsId",
                table: "Locations");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "ApplicableDiscountsItemHeaders");

            migrationBuilder.DropTable(
                name: "AppliedDiscounts");

            migrationBuilder.DropTable(
                name: "AttributeItemJuctions");

            migrationBuilder.DropTable(
                name: "CurrencyItem");

            migrationBuilder.DropTable(
                name: "Deliveries");

            migrationBuilder.DropTable(
                name: "DeliveryTypesShippingCarriers");

            migrationBuilder.DropTable(
                name: "GlobalizationLanguagesItem");

            migrationBuilder.DropTable(
                name: "GPCClassificationAttributeJunctionGlobalizationLanguages");

            migrationBuilder.DropTable(
                name: "GPCClassificationsGlobalizationLanguages");

            migrationBuilder.DropTable(
                name: "GPCJunction");

            migrationBuilder.DropTable(
                name: "ItemHeaderLocation");

            migrationBuilder.DropTable(
                name: "ItemHeaderVAT");

            migrationBuilder.DropTable(
                name: "ItemsOrderQuantities");

            migrationBuilder.DropTable(
                name: "LocationUser");

            migrationBuilder.DropTable(
                name: "OrderDetailsUserTransactions");

            migrationBuilder.DropTable(
                name: "SellerSellerDiscounts");

            migrationBuilder.DropTable(
                name: "Currency");

            migrationBuilder.DropTable(
                name: "DeliveryTypes");

            migrationBuilder.DropTable(
                name: "GPCAttributesJunction");

            migrationBuilder.DropTable(
                name: "GlobalizationLanguages");

            migrationBuilder.DropTable(
                name: "Vats");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "SellerDiscounts");

            migrationBuilder.DropTable(
                name: "GPCClassification");

            migrationBuilder.DropTable(
                name: "OutsideAttribute");

            migrationBuilder.DropTable(
                name: "DiscountTargets");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "ItemHeaders");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Sellers");

            migrationBuilder.DropTable(
                name: "ShippingDetails");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "ShippingCarriers");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
