// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

import {ERC20} from "@openzeppelin/contracts/token/ERC20/ERC20.sol";
import {Ownable} from "@openzeppelin/contracts/access/Ownable.sol";

/// @title RiceToken ($RICE) — in-game reward currency ng Maharlika Clans
/// @notice Tanging owner at approved na "rewarder" contracts lang ang pwedeng mag-mint.
contract RiceToken is ERC20, Ownable {
    mapping(address => bool) public rewarders;

    event RewarderSet(address indexed rewarder, bool allowed);

    constructor() ERC20("Maharlika Rice", "RICE") Ownable(msg.sender) {}

    function setRewarder(address rewarder, bool allowed) external onlyOwner {
        rewarders[rewarder] = allowed;
        emit RewarderSet(rewarder, allowed);
    }

    function mint(address to, uint256 amount) external {
        require(rewarders[msg.sender] || msg.sender == owner(), "RiceToken: not a rewarder");
        _mint(to, amount);
    }
}
