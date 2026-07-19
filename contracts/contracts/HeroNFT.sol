// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

import {ERC721} from "@openzeppelin/contracts/token/ERC721/ERC721.sol";
import {Ownable} from "@openzeppelin/contracts/access/Ownable.sol";
import {Strings} from "@openzeppelin/contracts/utils/Strings.sol";
import {Base64} from "@openzeppelin/contracts/utils/Base64.sol";

/// @title HeroNFT — collectible hero units ng Maharlika Clans
/// @notice Fully on-chain metadata (walang IPFS/server dependency — mas madaling i-maintain).
contract HeroNFT is ERC721, Ownable {
    using Strings for uint256;

    uint256 public nextId = 1;
    uint256 public maxPerWallet = 3;

    mapping(uint256 => uint8) public clanOf;
    mapping(address => uint256) public mintedBy;

    string[3] private clanNames = ["Araw", "Ulan", "Bakal"];
    string[3] private clanColors = ["#e8a33d", "#3d7de8", "#8a8f98"];

    constructor() ERC721("Maharlika Heroes", "MHERO") Ownable(msg.sender) {}

    function mintHero(uint8 clan) external returns (uint256 id) {
        require(clan < 3, "HeroNFT: invalid clan");
        require(mintedBy[msg.sender] < maxPerWallet, "HeroNFT: wallet limit reached");
        mintedBy[msg.sender] += 1;
        id = nextId++;
        clanOf[id] = clan;
        _safeMint(msg.sender, id);
    }

    function setMaxPerWallet(uint256 newMax) external onlyOwner {
        maxPerWallet = newMax;
    }

    function tokenURI(uint256 id) public view override returns (string memory) {
        _requireOwned(id);
        uint8 clan = clanOf[id];
        string memory svg = string.concat(
            '<svg xmlns="http://www.w3.org/2000/svg" width="350" height="350">',
            '<rect width="100%" height="100%" fill="#1a1d16"/>',
            '<circle cx="175" cy="150" r="70" fill="', clanColors[clan], '"/>',
            '<text x="175" y="280" font-family="monospace" font-size="28" fill="#eee" text-anchor="middle">',
            clanNames[clan], " Hero #", id.toString(),
            "</text></svg>"
        );
        string memory json = string.concat(
            '{"name":"', clanNames[clan], ' Hero #', id.toString(),
            '","description":"Hero unit ng Maharlika Clans.","attributes":[{"trait_type":"Clan","value":"',
            clanNames[clan],
            '"}],"image":"data:image/svg+xml;base64,', Base64.encode(bytes(svg)), '"}'
        );
        return string.concat("data:application/json;base64,", Base64.encode(bytes(json)));
    }
}
